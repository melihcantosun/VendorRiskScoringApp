using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.SecurityCompliance;

public sealed class MissingIsoRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (!profile.SecurityCerts.Contains("ISO27001"))
        {
            return RiskImpact.For(
                RiskDimension.Security,
                delta: 0.7,
                reason: RiskReasons.MissingIso,
                key: RiskKeys.MissingIso27001
            );
        }

        return null;
    }
}
