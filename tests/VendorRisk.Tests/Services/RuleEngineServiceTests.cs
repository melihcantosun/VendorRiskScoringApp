using Moq;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.Rules;
using VendorRisk.Domain.Services;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Tests.Services;

public class RuleEngineServiceTests
{
    private VendorProfile BuildProfile(
        int financial = 70,
        int sla = 93,
        int incidents = 1,
        IEnumerable<string>? certs = null,
        bool contract = true,
        bool privacy = true,
        bool pentest = true)
    {
        return VendorProfile.Create(
            financial,
            sla,
            incidents,
            certs ?? Array.Empty<string>(),
            contract,
            privacy,
            pentest
        ).Value!;
    }

    private Vendor BuildVendor(VendorProfile profile)
        => Vendor.Create("Test Vendor", profile).Value!;


    [Fact]
    public void AssessVendor_ReturnsSuccessResult()
    {
        var mockRule = new Mock<IRiskRule<VendorProfile>>();

        mockRule
            .Setup(x => x.Evaluate(It.IsAny<VendorProfile>()))
            .Returns(
                RiskImpact.For(
                    RiskDimension.Financial,
                    delta: 0.5,
                    reason: "test",
                    key: "testKey"
                ));

        var rules = new List<IRiskRule<VendorProfile>> { mockRule.Object };

        var similarity = new FakeSimilarityService();

        var service = new RuleEngineService(rules, similarity);

        var vendor = BuildVendor(BuildProfile(financial: 40));


        var result = service.AssessVendor(vendor);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        Assert.Equal(RiskLevel.Low, result.Value.FinalLevel);
        Assert.Equal(0.206, result.Value.FinalScore.Value, 3);

        Assert.Single(result.Value.GlobalReasons);
        Assert.Contains("sim:testKey", result.Value.GlobalReasons);
    }



    [Fact]
    public void AssessVendor_AppliesMultipleRules_AggregatesImpacts()
    {
        var rule1 = new Mock<IRiskRule<VendorProfile>>();
        var rule2 = new Mock<IRiskRule<VendorProfile>>();

        rule1
            .Setup(r => r.Evaluate(It.IsAny<VendorProfile>()))
            .Returns(
                    RiskImpact.For(
                    RiskDimension.Financial,
                    delta: 0.6,
                    reason: "low financial",
                    key: RiskKeys.LowCashFlow
                ));

        rule2
            .Setup(r => r.Evaluate(It.IsAny<VendorProfile>()))
            .Returns(
                    RiskImpact.For(
                    RiskDimension.Operational,
                    delta: 0.5,
                    reason: "sla bad",
                    key: RiskKeys.SlaDrop
                ));

        var rules = new List<IRiskRule<VendorProfile>> { rule1.Object, rule2.Object };
        var similarity = new FakeSimilarityService();
        var service = new RuleEngineService(rules, similarity);

        var vendor = BuildVendor(BuildProfile(financial: 40, sla: 80));


        var result = service.AssessVendor(vendor);

        Assert.True(result.IsSuccess);

        var risk = result.Value!;

        Assert.Equal(RiskLevel.Medium, risk.FinalLevel);
        Assert.Equal(0.413, risk.FinalScore.Value, 3);
        Assert.Equal(2, risk.GlobalReasons.Count);
        Assert.Contains($"sim:{RiskKeys.LowCashFlow}", risk.GlobalReasons);
        Assert.Contains($"sim:{RiskKeys.SlaDrop}", risk.GlobalReasons);

        Assert.Equal(4, risk.Dimensions.Count);
    }



    [Fact]
    public void AssessVendor_NoRulesTriggered_ReturnsLowRisk()
    {
        var mockRule = new Mock<IRiskRule<VendorProfile>>();
        mockRule
            .Setup(x => x.Evaluate(It.IsAny<VendorProfile>()))
            .Returns((RiskImpact?)null);

        var service = new RuleEngineService(
            new[] { mockRule.Object },
            new FakeSimilarityService());

        var vendor = BuildVendor(BuildProfile(financial: 90, sla: 99, incidents: 0));


        var result = service.AssessVendor(vendor);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        var risk = result.Value!;
        Assert.Equal(RiskLevel.Low, risk.FinalLevel);

        Assert.Empty(risk.GlobalReasons);

        Assert.Equal(4, risk.Dimensions.Count);
        Assert.All(risk.Dimensions, d => Assert.Equal(0, d.Score));
    }



    [Fact]
    public void AssessVendor_NormalizesScores_AndAssignsCorrectRiskLevel()
    {
        var rule = new Mock<IRiskRule<VendorProfile>>();
        rule
            .Setup(r => r.Evaluate(It.IsAny<VendorProfile>()))
            .Returns(
                RiskImpact.For(
                    RiskDimension.Security,
                    delta: 2.0,
                    reason: "security fail",
                    key: RiskKeys.FailedPenTest
                ));

        var service = new RuleEngineService(
            new[] { rule.Object },
            new FakeSimilarityService());

        var vendor = BuildVendor(BuildProfile());


        var result = service.AssessVendor(vendor);

        Assert.True(result.IsSuccess);

        var risk = result.Value!;
        Assert.Equal(0.154, risk.FinalScore.Value, 3);
        Assert.Equal(RiskLevel.Low, risk.FinalLevel);
    }
}
