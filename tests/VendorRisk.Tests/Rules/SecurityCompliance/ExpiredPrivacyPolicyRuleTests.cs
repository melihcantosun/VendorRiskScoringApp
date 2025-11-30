using VendorRisk.Domain.Rules.SecurityCompliance;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.SecurityCompliance;

public class ExpiredPrivacyPolicyRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenPrivacyPolicyInvalid()
    {
        var rule = new ExpiredPrivacyPolicyRule();

        var profile = VendorProfile.Create(
            financialHealth: 80,
            slaUptime: 99,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: true,
            privacyPolicyValid: false,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Compliance, result.Value.Dimension);
        Assert.Equal(RiskKeys.ExpiredPrivacyPolicy, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenPrivacyPolicyValid()
    {
        var rule = new ExpiredPrivacyPolicyRule();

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
