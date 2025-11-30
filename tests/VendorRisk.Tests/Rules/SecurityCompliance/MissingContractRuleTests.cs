using VendorRisk.Domain.Risk;
using VendorRisk.Domain.Rules.SecurityCompliance;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Rules.SecurityCompliance;

public class MissingContractRuleTests
{
    [Fact]
    public void Evaluate_ReturnsImpact_WhenContractInvalid()
    {
        var rule = new MissingContractRule();

        var profile = VendorProfile.Create(
            financialHealth: 70,
            slaUptime: 95,
            majorIncidentsLast12M: 0,
            securityCerts: Array.Empty<string>(),
            contractValid: false,
            privacyPolicyValid: true,
            pentestReportValid: true
        ).Value!;

        var result = rule.Evaluate(profile);

        Assert.NotNull(result);
        Assert.Equal(RiskDimension.Compliance, result.Value.Dimension);
        Assert.Equal(RiskKeys.ExpiredContract, result.Value.RiskItemKey);
    }

    [Fact]
    public void Evaluate_ReturnsNull_WhenContractValid()
    {
        var rule = new MissingContractRule();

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
