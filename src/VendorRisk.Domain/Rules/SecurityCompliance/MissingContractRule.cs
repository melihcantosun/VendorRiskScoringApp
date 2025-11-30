using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.SecurityCompliance;

public sealed class MissingContractRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (!profile.Documents.ContractValid)
        {
            return RiskImpact.For(
                RiskDimension.Compliance,
                delta: 0.6,
                reason: RiskReasons.ContractInvalid,
                key: RiskKeys.ExpiredContract);
        }

        return null;
    }
}
