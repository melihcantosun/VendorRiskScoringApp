using System.Reflection;
using Microsoft.EntityFrameworkCore;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Infrastructure.Persistence;
using VendorRisk.Infrastructure.Persistence.Repositories;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.Common;
using Xunit;

namespace VendorRisk.Tests.Infrastructure.Persistence;

public static class InMemoryDbHelper
{
    public static VendorDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VendorDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        return new VendorDbContext(options);
    }

    public static void SetId<T>(T entity, int id)
    {
        typeof(T).GetProperty("Id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(entity, id);
    }
}

public sealed class VendorRepositoryTests
{
    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_ShouldPersistVendor()
    {
        using var ctx = InMemoryDbHelper.CreateContext(nameof(AddAsync_ThenGetByIdAsync_ShouldPersistVendor));
        var repo = new VendorRepository(ctx);

        var profile = VendorProfile.Create(90, 99, 0, Array.Empty<string>(), true, true, true).Value!;
        var vendor = Vendor.Create("Acme", profile).Value!;
        InMemoryDbHelper.SetId(vendor, 1);

        await repo.AddAsync(vendor);
        await repo.SaveChangesAsync();

        var fetched = await repo.GetByIdAsync(1);

        Assert.NotNull(fetched);
        Assert.Equal("Acme", fetched!.Name);
        Assert.Equal(90, fetched.Profile.FinancialHealth.Value);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        using var ctx = InMemoryDbHelper.CreateContext(nameof(GetByIdAsync_ShouldReturnNull_WhenNotExists));
        var repo = new VendorRepository(ctx);

        var result = await repo.GetByIdAsync(999);

        Assert.Null(result);
    }
}

public sealed class RiskAssessmentRepositoryTests
{
    [Fact]
    public async Task GetLatestForVendorAsync_ShouldReturnAssessment_WhenExists()
    {
        var dbName = nameof(GetLatestForVendorAsync_ShouldReturnAssessment_WhenExists);
        using var ctx = InMemoryDbHelper.CreateContext(dbName);
        var repo = new RiskAssessmentRepository(ctx);

        var assessment = RiskAssessment.Create(
            vendorId: 5,
            finalScore: RiskScore.From(0.8),
            finalLevel: RiskLevel.High,
            dimensions: Enumerable.Empty<DimensionRisk>(),
            globalReasons: Enumerable.Empty<string>());

        typeof(RiskAssessment).GetProperty("CalculatedAt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(assessment, DateTime.UtcNow);

        await repo.AddAsync(assessment);
        await ctx.SaveChangesAsync();

        var latest = await repo.GetLatestForVendorAsync(5, CancellationToken.None);

        Assert.NotNull(latest);
        Assert.Equal(0.8, latest!.FinalScore.Value);
        Assert.Equal(RiskLevel.High, latest.FinalLevel);
    }

    [Fact]
    public async Task GetLatestForVendorAsync_ShouldReturnNull_WhenNone()
    {
        using var ctx = InMemoryDbHelper.CreateContext(nameof(GetLatestForVendorAsync_ShouldReturnNull_WhenNone));
        var repo = new RiskAssessmentRepository(ctx);

        var result = await repo.GetLatestForVendorAsync(99, CancellationToken.None);

        Assert.Null(result);
    }
}
