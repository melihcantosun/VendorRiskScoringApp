using VendorRisk.Domain.Common;

namespace VendorRisk.Domain.ValueObjects;

public sealed record class FinancialHealthScore
{
    public int Value { get; init; }

    protected FinancialHealthScore() { }

    public FinancialHealthScore(int value)
    {
        if (value is < 0 or > 100)
            throw new DomainException(ErrorMessages.FinancialHealthRange);

        Value = value;
    }

    public static FinancialHealthScore From(int value) => new(value);
}
