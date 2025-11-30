using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.SecurityCompliance;

public sealed class ExpiredPrivacyPolicyRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (!profile.Documents.PrivacyPolicyValid)
        {
            return RiskImpact.For(
                RiskDimension.Compliance,
                delta: 0.5,
                reason: RiskReasons.PrivacyPolicyExpired,
                key: RiskKeys.ExpiredPrivacyPolicy
            );
        }

        return null;
    }
}
