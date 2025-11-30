using VendorRisk.Domain.Risk;

namespace VendorRisk.Domain.Abstractions.Services;

public interface IRiskSimilarityService
{
    IReadOnlyList<string> BuildSimilarityExplanations(
        IReadOnlyList<RiskImpact> impacts);

    IReadOnlyList<string> GetMatchedKeys(IEnumerable<string?> keys);
}
