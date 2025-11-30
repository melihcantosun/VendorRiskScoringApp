namespace VendorRisk.Domain.Risk;

public readonly record struct RiskImpact
{
    public RiskDimension Dimension { get; }
    public double Delta { get; }
    public string Reason { get; }
    public string? RiskItemKey { get; }

    public RiskImpact(
        RiskDimension dimension,
        double delta,
        string reason,
        string? riskItemKey = null)
    {
        Dimension = dimension;
        Delta = delta;
        Reason = reason;
        RiskItemKey = riskItemKey;
    }

    public static RiskImpact For(
        RiskDimension dim,
        double delta,
        string reason,
        string? key = null)
        => new(dim, delta, reason, key);
}
