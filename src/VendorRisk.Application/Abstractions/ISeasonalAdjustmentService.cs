using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Application.Abstractions;

public interface ISeasonalAdjustmentService
{
    DimensionRisk[] AdjustDimensions(DimensionRisk[] dimensions);
    RiskScore AdjustFinalScore(RiskScore score);
}
