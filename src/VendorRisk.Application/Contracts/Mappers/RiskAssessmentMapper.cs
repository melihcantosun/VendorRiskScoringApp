using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Risk;

namespace VendorRisk.Application.Contracts.Mappers;

public static class RiskAssessmentMapper
{
    public static AssessVendorRiskResponse ToDto(RiskAssessment model)
    {
        return new AssessVendorRiskResponse(
            model.VendorId,
            model.FinalScore.Value,
            model.FinalLevel.ToString(),
            model.Dimensions
                 .Select(d => new DimensionRiskDto(
                     d.Dimension.ToString(),
                     d.Score,
                     d.Level.ToString(),
                     d.Reasons.ToList()
                 ))
                 .ToList(),
            model.GlobalReasons.ToList()
        );
    }
}
