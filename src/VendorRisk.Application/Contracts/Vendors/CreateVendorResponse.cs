namespace VendorRisk.Application.Contracts.Vendors;

public sealed record CreateVendorResponse(
    int VendorId,
    string Name
);
