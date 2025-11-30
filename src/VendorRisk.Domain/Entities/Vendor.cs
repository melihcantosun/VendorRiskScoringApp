using VendorRisk.Domain.Common;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Domain.Entities;

public sealed class Vendor
{
    public int Id { get; private set; }
    public string Name { get; private set; } = default!;
    public VendorProfile Profile { get; private set; } = default!;
    public RiskAssessment? LastRiskAssessment { get; private set; }

    private Vendor() { }

    private Vendor(string name, VendorProfile profile)
    {
        Name = name;
        Profile = profile;
    }

    public static Result<Vendor> Create(string name, VendorProfile profile)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Vendor>.Failure(
                ErrorCodes.NameRequired,
                ErrorMessages.NameRequired);
        }

        var vendor = new Vendor(name, profile);
        return Result<Vendor>.Success(vendor);
    }

    public Result<Unit> UpdateProfile(VendorProfile profile)
    {
        Profile = profile;
        return Result<Unit>.Success(Unit.Value);
    }

    public Result<Unit> UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<Unit>.Failure(
                ErrorCodes.NameRequired,
                ErrorMessages.NameRequired);
        }

        Name = name;
        return Result<Unit>.Success(Unit.Value);
    }

    public void UpdateLastRisk(RiskAssessment assessment)
    {
        LastRiskAssessment = assessment;
    }
}
