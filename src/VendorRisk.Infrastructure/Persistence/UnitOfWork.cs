using VendorRisk.Domain.Abstractions.Repositories;

namespace VendorRisk.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly VendorDbContext _context;

    public UnitOfWork(VendorDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
