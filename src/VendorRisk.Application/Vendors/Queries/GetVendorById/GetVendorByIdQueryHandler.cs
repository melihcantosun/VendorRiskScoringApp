using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Common.Cache;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Common;

namespace VendorRisk.Application.Vendors.Queries.GetVendorById;

public sealed class GetVendorByIdQueryHandler
    : IRequestHandler<GetVendorByIdQuery, AppResult<VendorDto>>
{
    private readonly IVendorRepository _vendorRepository;
    private readonly ICacheService _cache;

    public GetVendorByIdQueryHandler(
        IVendorRepository vendorRepository,
        ICacheService cache)
    {
        _vendorRepository = vendorRepository;
        _cache = cache;
    }

    public async Task<AppResult<VendorDto>> Handle(
        GetVendorByIdQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.Vendor(request.VendorId);

        var cached = await _cache.GetAsync<VendorDto>(cacheKey, cancellationToken);
        if (cached is not null)
            return AppResult<VendorDto>.Ok(cached);

        var vendor = await _vendorRepository.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult<VendorDto>.Fail(
                ErrorCodes.VendorNotFound,
                $"Vendor {request.VendorId} not found."
            );
        }

        var dto = new VendorDto(
            vendor.Id,
            vendor.Name,
            vendor.Profile.FinancialHealth.Value,
            vendor.Profile.SlaUptime.Value,
            vendor.Profile.MajorIncidentsLast12M,
            vendor.Profile.SecurityCerts,
            vendor.Profile.Documents.ContractValid,
            vendor.Profile.Documents.PrivacyPolicyValid,
            vendor.Profile.Documents.PentestReportValid
        );

        await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5), cancellationToken);

        return AppResult<VendorDto>.Ok(dto);
    }
}
