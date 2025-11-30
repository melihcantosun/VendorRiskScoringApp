using VendorRisk.Domain.Rules.Operational;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.Operational;

public class HighIncidentRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenIncidentsAbove2()
    {
        var rule = new HighIncidentRule();

        var profile = VendorProfile.Create(
            financialHealth: 70,
            slaUptime: 97,
            majorIncidentsLast12M: 3,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Operational, result.Value.Dimension);
        Assert.Equal(RiskKeys.MajorIncident, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenIncidents2OrLower()
    {
        var rule = new HighIncidentRule();

        var profile = VendorProfile.Create(
            financialHealth: 70,
            slaUptime: 97,
            majorIncidentsLast12M: 2,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.Null(result);
    }
}
