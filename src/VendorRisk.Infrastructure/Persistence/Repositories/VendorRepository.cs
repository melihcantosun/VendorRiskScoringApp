using Microsoft.EntityFrameworkCore;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Entities;
using VendorRisk.Infrastructure.Persistence;

namespace VendorRisk.Infrastructure.Persistence.Repositories;

public sealed class VendorRepository : IVendorRepository
{
    private readonly VendorDbContext _db;

    public VendorRepository(VendorDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        await _db.Vendors.AddAsync(vendor, cancellationToken);
    }

    public async Task<IReadOnlyList<Vendor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Vendors
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task<Vendor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _db.Vendors
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public Task UpdateAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        _db.Vendors.Update(vendor);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var vendor = await _db.Vendors.FindAsync(new object[] { id }, cancellationToken);
        if (vendor is null)
        {
            return;
        }

        _db.Vendors.Remove(vendor);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
