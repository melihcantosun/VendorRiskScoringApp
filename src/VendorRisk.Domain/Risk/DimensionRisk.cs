using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VendorRisk.Domain.Risk;

public sealed class DimensionRisk
{
    public RiskDimension Dimension { get; }
    public double Score { get; }
    public RiskLevel Level { get; }
    public IReadOnlyList<string> Reasons { get; }

    [JsonConstructor]
    public DimensionRisk(
        RiskDimension dimension,
        double score,
        RiskLevel level,
        IReadOnlyList<string> reasons)
    {
        Dimension = dimension;
        Score = score;
        Level = level;
        Reasons = reasons?.ToArray() ?? Array.Empty<string>();
    }
}
