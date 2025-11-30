using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Common.Cache;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Application.Contracts.Mappers;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.Common;
using Microsoft.Extensions.Logging;
using VendorRisk.Application.Abstractions;

namespace VendorRisk.Application.Vendors.Commands.EvaluateVendorRisk;

public sealed class EvaluateVendorRiskCommandHandler
    : IRequestHandler<EvaluateVendorRiskCommand, AppResult<AssessVendorRiskResponse>>
{
    private readonly IVendorRepository _vendors;
    private readonly IRiskEngine _riskEngine;
    private readonly IRiskAssessmentRepository _assessments;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<EvaluateVendorRiskCommandHandler> _logger;
    private readonly ICacheService _cache;
    private readonly ISeasonalAdjustmentService _seasonal;

    public EvaluateVendorRiskCommandHandler(
        IVendorRepository vendors,
        IRiskEngine riskEngine,
        IRiskAssessmentRepository assessments,
        IUnitOfWork uow,
        ILogger<EvaluateVendorRiskCommandHandler> logger,
        ICacheService cache,
        ISeasonalAdjustmentService seasonal)
    {
        _vendors = vendors;
        _riskEngine = riskEngine;
        _assessments = assessments;
        _uow = uow;
        _logger = logger;
        _cache = cache;
        _seasonal = seasonal;
    }

    public async Task<AppResult<AssessVendorRiskResponse>> Handle(
        EvaluateVendorRiskCommand request,
        CancellationToken cancellationToken)
    {
        var vendor = await _vendors.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult<AssessVendorRiskResponse>.Fail(
                ErrorCodes.VendorNotFound,
                string.Format(ErrorMessages.VendorNotFoundTemplate, request.VendorId));
        }

        var riskResult = _riskEngine.AssessVendor(vendor);

        if (!riskResult.IsSuccess)
        {
            return AppResult<AssessVendorRiskResponse>.Fail(
                ErrorCodes.RiskEvaluationFailed,
                riskResult.ErrorMessage ?? ErrorMessages.RiskEvaluationFailed);
        }

        var assessment = riskResult.Value!;
        var adjustedDimensions = _seasonal.AdjustDimensions(assessment.Dimensions.ToArray());
        var adjustedFinalScore = _seasonal.AdjustFinalScore(assessment.FinalScore);
        var adjustedFinalLevel = adjustedFinalScore.Value switch
        {
            <= 0.25 => RiskLevel.Low,
            <= 0.50 => RiskLevel.Medium,
            <= 0.75 => RiskLevel.High,
            _ => RiskLevel.Critical
        };

        var adjustedAssessment = RiskAssessment.Create(
            assessment.VendorId,
            adjustedFinalScore,
            adjustedFinalLevel,
            adjustedDimensions,
            assessment.GlobalReasons);

        try
        {
            await _assessments.AddAsync(adjustedAssessment, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "RiskAssessed | VendorId={VendorId} | Score={Score} | Level={Level}",
                vendor.Id,
                adjustedAssessment.FinalScore.Value,
                adjustedAssessment.FinalLevel.ToString());

            await _cache.RemoveAsync(CacheKeys.VendorRisk(request.VendorId), cancellationToken);
            await _cache.RemoveAsync(CacheKeys.VendorRiskHistory(request.VendorId), cancellationToken);
        }
        catch (Exception ex)
        {
            return AppResult<AssessVendorRiskResponse>.Fail(
                ErrorCodes.DbError,
                string.Format(ErrorMessages.SaveRiskAssessmentFailedTemplate, ex.Message));
        }

        var dto = RiskAssessmentMapper.ToDto(assessment);

        return AppResult<AssessVendorRiskResponse>.Ok(dto);
    }
}
