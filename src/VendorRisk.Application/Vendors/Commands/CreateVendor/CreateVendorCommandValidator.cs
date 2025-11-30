using FluentValidation;
using VendorRisk.Application.Vendors.Commands.CreateVendor;

public sealed class CreateVendorCommandValidator : AbstractValidator<CreateVendorCommand>
{
    public CreateVendorCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FinancialHealth).InclusiveBetween(0, 100);
        RuleFor(x => x.SlaUptime).InclusiveBetween(0, 100);
        RuleFor(x => x.MajorIncidentsLast12M).GreaterThanOrEqualTo(0);

        RuleFor(x => x.SecurityCerts)
            .NotNull().WithMessage("Security certificates list cannot be null.");

        RuleForEach(x => x.SecurityCerts)
            .Must(cert => !string.IsNullOrWhiteSpace(cert))
            .WithMessage("Security certificates cannot contain empty or whitespace values.");
    }
}
