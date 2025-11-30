using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Mappers;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Common;

namespace VendorRisk.Application.Vendors.Queries.GetVendorRisk;

public sealed class GetVendorRiskQueryHandler
    : IRequestHandler<GetVendorRiskQuery, AppResult<AssessVendorRiskResponse>>
{
    private readonly IVendorRepository _vendorRepository;
    private readonly IRiskAssessmentRepository _riskRepository;

    public GetVendorRiskQueryHandler(
        IVendorRepository vendorRepository,
        IRiskAssessmentRepository riskRepository)
    {
        _vendorRepository = vendorRepository;
        _riskRepository = riskRepository;
    }

    public async Task<AppResult<AssessVendorRiskResponse>> Handle(
        GetVendorRiskQuery request,
        CancellationToken cancellationToken)
    {
        var vendor = await _vendorRepository.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult<AssessVendorRiskResponse>.Fail(ErrorCodes.VendorNotFound, ErrorMessages.VendorNotFound);
        }

        var risk = await _riskRepository.GetLatestForVendorAsync(vendor.Id, cancellationToken);

        if (risk is null)
        {
            return AppResult<AssessVendorRiskResponse>.Fail(
                ErrorCodes.NoRiskData,
                ErrorMessages.NoRiskData);
        }

        var dto = RiskAssessmentMapper.ToDto(risk);

        return AppResult<AssessVendorRiskResponse>.Ok(dto);
    }
}
