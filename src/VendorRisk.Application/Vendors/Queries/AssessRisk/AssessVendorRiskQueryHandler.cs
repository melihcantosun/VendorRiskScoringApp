using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Mappers;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Common;

namespace VendorRisk.Application.Vendors.Queries.AssessRisk;

public sealed class AssessVendorRiskQueryHandler
    : IRequestHandler<AssessVendorRiskQuery, AppResult<AssessVendorRiskResponse>>
{
    private readonly IVendorRepository _vendorRepo;
    private readonly IRiskEngine _riskEngine;

    public AssessVendorRiskQueryHandler(
        IVendorRepository vendorRepo,
        IRiskEngine riskEngine)
    {
        _vendorRepo = vendorRepo;
        _riskEngine = riskEngine;
    }

    public async Task<AppResult<AssessVendorRiskResponse>> Handle(
        AssessVendorRiskQuery query,
        CancellationToken ct)
    {
        var vendor = await _vendorRepo.GetByIdAsync(query.VendorId, ct);

        if (vendor is null)
            return AppResult<AssessVendorRiskResponse>.Fail(
                ErrorCodes.VendorNotFound,
                string.Format(ErrorMessages.VendorNotFoundTemplate, query.VendorId));

        var assessmentResult = _riskEngine.AssessVendor(vendor);

        if (!assessmentResult.IsSuccess)
        {
            var code = assessmentResult.ErrorCode ?? ErrorCodes.RiskEngineError;
            var msg = assessmentResult.ErrorMessage ?? ErrorMessages.RiskAssessmentFailed;

            return AppResult<AssessVendorRiskResponse>.Fail(code, msg);
        }

        var risk = assessmentResult.Value!;

        var dto = RiskAssessmentMapper.ToDto(risk);

        return AppResult<AssessVendorRiskResponse>.Ok(dto);
    }
}
