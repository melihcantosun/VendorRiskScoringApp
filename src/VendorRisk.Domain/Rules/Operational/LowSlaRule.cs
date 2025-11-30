using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.Operational;

public sealed class LowSlaRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (profile.SlaUptime.Value < 95)
        {
            return RiskImpact.For(
                RiskDimension.Operational,
                delta: 0.5,
                reason: RiskReasons.SlaBelowThreshold,
                key: RiskKeys.SlaDrop
            );
        }

        return null;
    }
}
