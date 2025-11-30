using Microsoft.EntityFrameworkCore;
using VendorRisk.Domain.Entities;
using System.Reflection;
using VendorRisk.Domain.Risk;

namespace VendorRisk.Infrastructure.Persistence;

public class VendorDbContext : DbContext
{
    public VendorDbContext(DbContextOptions<VendorDbContext> options)
        : base(options) { }

    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<RiskAssessment> RiskAssessments => Set<RiskAssessment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}
