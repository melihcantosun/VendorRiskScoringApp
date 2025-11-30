using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.Financial;

public sealed class StrongFinancialHealthRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (profile.FinancialHealth.Value > 80)
        {
            return RiskImpact.For(
                RiskDimension.Financial,
                delta: -0.3,
                reason: RiskReasons.FinancialHealthStrong,
                key: RiskKeys.StrongFinancialHealth
            );
        }

        return null;
    }
}
