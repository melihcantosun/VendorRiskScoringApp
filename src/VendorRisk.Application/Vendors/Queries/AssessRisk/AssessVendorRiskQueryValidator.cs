using FluentValidation;

namespace VendorRisk.Application.Vendors.Queries.AssessRisk;

public sealed class AssessVendorRiskQueryValidator
    : AbstractValidator<AssessVendorRiskQuery>
{
    public AssessVendorRiskQueryValidator()
    {
        RuleFor(x => x.VendorId).GreaterThan(0);
    }
}
