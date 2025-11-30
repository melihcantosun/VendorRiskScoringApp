using VendorRisk.Domain.Risk;

namespace VendorRisk.Domain.Rules;

public interface IRiskRule<in T>
{
    RiskImpact? Evaluate(T input);
}
