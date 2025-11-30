using VendorRisk.Domain.Rules.Financial;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.Financial;

public class StrongFinancialHealthRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenAbove80()
    {
        var rule = new StrongFinancialHealthRule();

        var profile = VendorProfile.Create(
            financialHealth: 90,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Financial, result.Value.Dimension);
        Assert.Equal(RiskKeys.StrongFinancialHealth, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_When80OrBelow()
    {
        var rule = new StrongFinancialHealthRule();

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

        Assert.Null(result);
    }
}
