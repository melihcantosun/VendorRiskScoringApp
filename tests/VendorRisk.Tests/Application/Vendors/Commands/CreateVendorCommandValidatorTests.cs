using VendorRisk.Application.Vendors.Commands.CreateVendor;

namespace VendorRisk.Tests.Application.Vendors.Commands;

public sealed class CreateVendorCommandValidatorTests
{
    private readonly CreateVendorCommandValidator _validator = new();

    private static CreateVendorCommand BuildValidCommand(IReadOnlyList<string>? certs)
        => new(
            Name: "Acme",
            FinancialHealth: 80,
            SlaUptime: 95,
            MajorIncidentsLast12M: 0,
            SecurityCerts: certs!,
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: true);

    [Fact]
    public void Validate_ShouldFail_WhenSecurityCertsIsNull()
    {
        var command = BuildValidCommand(null!);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "SecurityCerts");
    }

    [Fact]
    public void Validate_ShouldFail_WhenSecurityCertsContainsEmptyString()
    {
        var command = BuildValidCommand(new[] { "" });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.StartsWith("SecurityCerts"));
    }

    [Fact]
    public void Validate_ShouldFail_WhenSecurityCertsContainsWhitespaceOnly()
    {
        var command = BuildValidCommand(new[] { "  ", "ISO27001" });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.StartsWith("SecurityCerts"));
    }

    [Fact]
    public void Validate_ShouldPass_WhenSecurityCertsIsEmptyList()
    {
        var command = BuildValidCommand(Array.Empty<string>());

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }
}
