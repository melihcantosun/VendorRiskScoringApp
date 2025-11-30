namespace VendorRisk.Domain.Abstractions.Persistence;

using VendorRisk.Domain.Entities;

public interface IVendorRepository
{
    Task AddAsync(Vendor vendor, CancellationToken ct);
    Task<Vendor?> GetByIdAsync(int id, CancellationToken ct);
    Task UpdateAsync(Vendor vendor, CancellationToken ct);
}
