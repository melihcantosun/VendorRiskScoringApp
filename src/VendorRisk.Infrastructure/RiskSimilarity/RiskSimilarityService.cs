using System.Collections.Frozen;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Risk;

namespace VendorRisk.Infrastructure.RiskSimilarity;

public sealed class RiskSimilarityService : IRiskSimilarityService
{
    private readonly FrozenDictionary<string, FrozenSet<string>> _similarityMatrix;

    public RiskSimilarityService(
        FrozenDictionary<string, FrozenSet<string>> similarityMatrix)
    {
        _similarityMatrix = similarityMatrix;
    }

    public IReadOnlyList<string> BuildSimilarityExplanations(
        IReadOnlyList<RiskImpact> impacts)
    {
        List<string> explanations = new();

        foreach (var impact in impacts)
        {
            if (impact.RiskItemKey is null)
                continue;

            if (!_similarityMatrix.TryGetValue(impact.RiskItemKey, out var related))
                continue;

            if (related.Count == 0)
                continue;

            string list = string.Join(", ", related);

            string explanation =
                $"{impact.RiskItemKey} correlates with: {list}";

            explanations.Add(explanation);
        }

        return explanations;
    }

    public IReadOnlyList<string> GetMatchedKeys(IEnumerable<string?> keys)
    {
        List<string> matched = new();

        foreach (var key in keys)
        {
            if (key is null)
                continue;

            if (_similarityMatrix.ContainsKey(key))
            {
                matched.Add(key);
            }
        }

        return matched;
    }
}
