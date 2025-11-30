using VendorRisk.Domain.Rules.SecurityCompliance;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.SecurityCompliance;

public class MissingIsoRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenISO27001Missing()
    {
        var rule = new MissingIsoRule();

        var profile = VendorProfile.Create(
            financialHealth: 80,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Security, result.Value.Dimension);
        Assert.Equal(RiskKeys.MissingIso27001, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenISO27001Present()
    {
        var rule = new MissingIsoRule();

        var profile = VendorProfile.Create(
            financialHealth: 80,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: new[] { "ISO27001" },
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.Null(result);
    }
}
