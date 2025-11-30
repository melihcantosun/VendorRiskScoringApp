using VendorRisk.Domain.Rules.Operational;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.Operational;

public class LowSlaRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenSlaBelow95()
    {
        var rule = new LowSlaRule();

        var profile = VendorProfile.Create(
            financialHealth: 70,
            slaUptime: 90,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Operational, result.Value.Dimension);
        Assert.Equal(RiskKeys.SlaDrop, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenSla95OrHigher()
    {
        var rule = new LowSlaRule();

        var profile = VendorProfile.Create(
            financialHealth: 70,
            slaUptime: 95,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.Null(result);
    }
}
