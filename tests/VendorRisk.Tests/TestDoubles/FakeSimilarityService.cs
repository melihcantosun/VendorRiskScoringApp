using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Risk;

public sealed class FakeSimilarityService : IRiskSimilarityService
{
    public IReadOnlyList<string> BuildSimilarityExplanations(IReadOnlyList<RiskImpact> impacts)
    {
        return impacts
            .Where(i => i.RiskItemKey != null)
            .Select(i => $"sim:{i.RiskItemKey}")
            .ToList();
    }

    public IReadOnlyList<string> GetMatchedKeys(IEnumerable<string?> keys)
    {
        return keys.Where(k => k is not null).Select(k => k!).ToList();
    }
}
