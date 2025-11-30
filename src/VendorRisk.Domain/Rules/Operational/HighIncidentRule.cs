using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Rules.Operational;

public sealed class HighIncidentRule : IRiskRule<VendorProfile>
{
    public RiskImpact? Evaluate(VendorProfile profile)
    {
        if (profile.MajorIncidentsLast12M > 2)
        {
            return RiskImpact.For(
                RiskDimension.Operational,
                delta: 0.6,
                reason: RiskReasons.MultipleMajorIncidents,
                key: RiskKeys.MajorIncident
            );
        }

        return null;
    }
}
