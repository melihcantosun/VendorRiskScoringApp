using VendorRisk.Domain.Common;

namespace VendorRisk.Domain.ValueObjects;

public sealed record class RiskScore
{
    public double Value { get; }

    public RiskScore(double value)
    {
        if (value is < 0.0 or > 1.0)
            throw new DomainException(ErrorMessages.RiskScoreRange);

        Value = value;
    }

    protected RiskScore() { }

    public static RiskScore From(double value) => new(value);
}
