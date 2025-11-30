using VendorRisk.Domain.Rules.Financial;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Domain.Risk;

namespace VendorRisk.Tests.Rules.Financial;

public class LowFinancialHealthRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenFinancialHealthBelow50()
    {
        var rule = new LowFinancialHealthRule();

        var profile = VendorProfile.Create(
            financialHealth: 45,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: new List<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var impact = rule.Evaluate(profile);

        Assert.NotNull(impact);
        Assert.Equal(RiskDimension.Financial, impact.Value.Dimension);
        Assert.Equal(RiskKeys.LowCashFlow, impact.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenFinancialHealth50OrHigher()
    {
        var rule = new LowFinancialHealthRule();

        var profile = VendorProfile.Create(
            financialHealth: 60,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: new List<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var impact = rule.Evaluate(profile);

        Assert.Null(impact);
    }
}
