using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Common;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.Rules;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Services;

public sealed class RuleEngineService : IRiskEngine
{
    private readonly IReadOnlyList<IRiskRule<VendorProfile>> _rules;
    private readonly IRiskSimilarityService _similarityService;

    private const double FinancialWeight = 0.4;
    private const double OperationalWeight = 0.3;
    private const double SecurityComplianceWeight = 0.3;

    public RuleEngineService(
        IEnumerable<IRiskRule<VendorProfile>> rules,
        IRiskSimilarityService similarityService)
    {
        _rules = rules.ToArray();
        _similarityService = similarityService;
    }

    public Result<RiskAssessment> AssessVendor(Vendor vendor)
    {
        var profile = vendor.Profile;

        List<RiskImpact> impacts = new(_rules.Count);

        foreach (var rule in _rules)
        {
            var impact = rule.Evaluate(profile);
            if (impact is not null)
            {
                impacts.Add(impact.Value);
            }
        }

        double[] dimensionScores = new double[4];
        int[] dimensionCounts = new int[4];
        List<string>[] reasonsPerDim =
        {
            new(),
            new(),
            new(),
            new()
        };

        foreach (var impact in impacts)
        {
            int idx = (int)impact.Dimension;

            dimensionScores[idx] += impact.Delta;
            dimensionCounts[idx] += 1;
            reasonsPerDim[idx].Add(impact.Reason);
        }

        double Normalize(double value)
        {
            value = Math.Clamp(value, 0, 1);
            return Math.Round(value, 4);
        }

        RiskDimension[] dims = Enum.GetValues<RiskDimension>();

        List<DimensionRisk> dimResults = new(4);

        foreach (var dim in dims)
        {
            int i = (int)dim;

            double rawScore = dimensionCounts[i] > 0
                ? dimensionScores[i] / dimensionCounts[i]
                : 0;

            double final = Normalize(rawScore);

            var level = final switch
            {
                <= 0.25 => RiskLevel.Low,
                <= 0.50 => RiskLevel.Medium,
                <= 0.75 => RiskLevel.High,
                _ => RiskLevel.Critical
            };

            dimResults.Add(
                new DimensionRisk(
                    dim,
                    final,
                    level,
                    reasonsPerDim[i]
                )
            );
        }

        double financial = dimResults.First(x => x.Dimension == RiskDimension.Financial).Score;
        double operational = dimResults.First(x => x.Dimension == RiskDimension.Operational).Score;

        double security = dimResults.First(x => x.Dimension == RiskDimension.Security).Score;
        double compliance = dimResults.First(x => x.Dimension == RiskDimension.Compliance).Score;

        double finalScore =
            (financial * FinancialWeight) +
            (operational * OperationalWeight) +
            (((security + compliance) / 2) * SecurityComplianceWeight);

        double similarityBoost = CalculateSimilarityBoost(impacts, _similarityService);
        finalScore = finalScore * (1 + similarityBoost);

        var normalizedFinal = Normalize(finalScore);
        var finalLevel = normalizedFinal switch
        {
            <= 0.25 => RiskLevel.Low,
            <= 0.50 => RiskLevel.Medium,
            <= 0.75 => RiskLevel.High,
            _ => RiskLevel.Critical
        };

        var similarityReasons = _similarityService.BuildSimilarityExplanations(impacts);

        var assessment = RiskAssessment.Create(
            vendor.Id,
            RiskScore.From(normalizedFinal),
            finalLevel,
            dimResults,
            similarityReasons
        );

        return Result<RiskAssessment>.Success(assessment);
    }

    private double CalculateSimilarityBoost(
        IReadOnlyList<RiskImpact> impacts,
        IRiskSimilarityService similarityService)
    {
        var keys = impacts
            .Select(i => i.RiskItemKey)
            .Where(k => k is not null)
            .ToArray();

        var matched = similarityService.GetMatchedKeys(keys);

        double boost = matched.Count * 0.03;

        if (boost > 0.30)
            boost = 0.30;

        return boost;
    }
}
