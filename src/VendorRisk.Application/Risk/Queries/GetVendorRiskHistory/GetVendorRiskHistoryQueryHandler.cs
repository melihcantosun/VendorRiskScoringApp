using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Common.Cache;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Application.Contracts.Risk;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Common;

namespace VendorRisk.Application.Risk.Queries.GetVendorRiskHistory;

public sealed class GetVendorRiskHistoryQueryHandler
    : IRequestHandler<GetVendorRiskHistoryQuery, AppResult<IReadOnlyList<RiskHistoryItemResponse>>>
{
    private readonly IVendorRepository _vendorRepository;
    private readonly IRiskAssessmentRepository _riskRepository;
    private readonly ICacheService _cache;

    public GetVendorRiskHistoryQueryHandler(
        IVendorRepository vendorRepository,
        IRiskAssessmentRepository riskRepository,
        ICacheService cache)
    {
        _vendorRepository = vendorRepository;
        _riskRepository = riskRepository;
        _cache = cache;
    }

    public async Task<AppResult<IReadOnlyList<RiskHistoryItemResponse>>> Handle(
        GetVendorRiskHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.VendorRiskHistory(request.VendorId);

        var cached = await _cache.GetAsync<IReadOnlyList<RiskHistoryItemResponse>>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return AppResult<IReadOnlyList<RiskHistoryItemResponse>>.Ok(cached);
        }

        var vendor = await _vendorRepository.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult<IReadOnlyList<RiskHistoryItemResponse>>.Fail(
                ErrorCodes.VendorNotFound,
                $"Vendor {request.VendorId} not found.");
        }

        var history = await _riskRepository.GetHistoryForVendorAsync(
            request.VendorId,
            cancellationToken);

        var items = history
            .Select(h => new RiskHistoryItemResponse(
                h.Id,
                h.FinalScore.Value,
                h.FinalLevel.ToString(),
                h.CalculatedAt,
                h.Dimensions.Select(d => new DimensionRiskDto(
                    d.Dimension.ToString(),
                    d.Score,
                    d.Level.ToString(),
                    d.Reasons.ToList()
                )).ToList(),
                h.GlobalReasons.ToList()))
            .ToList();

        await _cache.SetAsync(cacheKey, items, TimeSpan.FromMinutes(15), cancellationToken);

        return AppResult<IReadOnlyList<RiskHistoryItemResponse>>.Ok(items);
    }
}
