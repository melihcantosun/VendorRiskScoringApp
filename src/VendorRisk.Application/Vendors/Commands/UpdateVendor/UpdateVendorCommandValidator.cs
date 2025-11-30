using FluentValidation;

namespace VendorRisk.Application.Vendors.Commands.UpdateVendor;

public sealed class UpdateVendorCommandValidator : AbstractValidator<UpdateVendorCommand>
{
    public UpdateVendorCommandValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.FinancialHealth)
            .InclusiveBetween(0, 100);

        RuleFor(x => x.SlaUptime)
            .InclusiveBetween(0, 100);

        RuleFor(x => x.MajorIncidentsLast12M)
            .GreaterThanOrEqualTo(0);
    }
}
