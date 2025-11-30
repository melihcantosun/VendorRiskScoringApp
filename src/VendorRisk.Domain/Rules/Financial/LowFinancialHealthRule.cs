using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.Financial;

public sealed class LowFinancialHealthRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (profile.FinancialHealth.Value < 50)
        {
            return RiskImpact.For(
                RiskDimension.Financial,
                delta: 0.6,
                reason: RiskReasons.FinancialHealthLow,
                key: RiskKeys.LowCashFlow
            );
        }

        return null;
    }
}
