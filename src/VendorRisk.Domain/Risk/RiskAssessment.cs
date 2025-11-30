using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Risk;

public sealed class RiskAssessment
{
    private readonly DimensionRisk[] _dimensions;
    private readonly string[] _globalReasons;

    public int Id { get; private set; }
    public int VendorId { get; private set; }
    public RiskScore FinalScore { get; private set; }
    public RiskLevel FinalLevel { get; private set; }

    public DateTime CalculatedAt { get; private set; }

    public IReadOnlyList<DimensionRisk> Dimensions => _dimensions;
    public IReadOnlyList<string> GlobalReasons => _globalReasons;

    private RiskAssessment() { }

    private RiskAssessment(
        int vendorId,
        RiskScore finalScore,
        RiskLevel finalLevel,
        DimensionRisk[] dimensions,
        string[] globalReasons)
    {
        VendorId = vendorId;
        FinalScore = finalScore;
        FinalLevel = finalLevel;
        _dimensions = dimensions;
        _globalReasons = globalReasons;
        CalculatedAt = DateTime.UtcNow;
    }

    public static RiskAssessment Create(
        int vendorId,
        RiskScore finalScore,
        RiskLevel finalLevel,
        IEnumerable<DimensionRisk> dimensions,
        IEnumerable<string> globalReasons)
    {
        return new RiskAssessment(
            vendorId,
            finalScore,
            finalLevel,
            dimensions.ToArray(),
            globalReasons.ToArray());
    }
}
