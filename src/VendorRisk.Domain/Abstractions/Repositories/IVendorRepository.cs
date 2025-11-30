using VendorRisk.Domain.Entities;

namespace VendorRisk.Domain.Abstractions.Repositories;

public interface IVendorRepository
{
    Task<Vendor?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Vendor vendor, CancellationToken ct = default);
    Task<IReadOnlyList<Vendor>> GetAllAsync(CancellationToken ct = default);
    Task UpdateAsync(Vendor vendor, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
