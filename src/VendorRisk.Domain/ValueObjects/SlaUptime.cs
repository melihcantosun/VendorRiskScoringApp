using VendorRisk.Domain.Common;

namespace VendorRisk.Domain.ValueObjects;

public sealed record class SlaUptime
{
    public int Value { get; init; }

    protected SlaUptime() { }

    public SlaUptime(int value)
    {
        if (value is < 0 or > 100)
            throw new DomainException(ErrorMessages.SlaUptimeRange);

        Value = value;
    }

    public static SlaUptime From(int value) => new(value);
}
