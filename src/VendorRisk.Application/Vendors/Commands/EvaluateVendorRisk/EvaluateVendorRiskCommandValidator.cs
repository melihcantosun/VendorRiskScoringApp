using FluentValidation;

namespace VendorRisk.Application.Vendors.Commands.EvaluateVendorRisk;

public sealed class EvaluateVendorRiskCommandValidator 
    : AbstractValidator<EvaluateVendorRiskCommand>
{
    public EvaluateVendorRiskCommandValidator()
    {
        RuleFor(x => x.VendorId)
            .NotEmpty().WithMessage("VendorId must be provided.");
    }
}
