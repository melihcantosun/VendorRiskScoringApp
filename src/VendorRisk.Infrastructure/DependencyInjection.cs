using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VendorRisk.Infrastructure.Persistence;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Infrastructure.Persistence.Repositories;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Infrastructure.RiskSimilarity;
using VendorRisk.Infrastructure.Persistence.Seed;
using StackExchange.Redis;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Infrastructure.Caching;
using VendorRisk.Infrastructure.Configuration;
using VendorRisk.Application.Abstractions;
using VendorRisk.Infrastructure.Seasonality;

namespace VendorRisk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var matrixPath = Path.Combine(
            AppContext.BaseDirectory,
            "RiskSimilarity",
            "Data",
            "RiskFactorMatrix.json");

        var similarityMatrix = RiskFactorMatrixLoader.LoadFromFile(matrixPath);

        services.AddDbContext<VendorDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString(ConfigKeys.VendorDb),
                    npg => npg.MigrationsAssembly(typeof(VendorDbContext).Assembly.FullName))
                   .UseSnakeCaseNamingConvention()
        );

        services.AddScoped<IVendorRepository, VendorRepository>();
        services.AddScoped<IRiskAssessmentRepository, RiskAssessmentRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton(similarityMatrix);
        services.AddScoped<DatabaseSeeder>();

        services.AddSingleton<IRiskSimilarityService, RiskSimilarityService>();
        services.AddSingleton<ISeasonalAdjustmentService, SeasonalAdjustmentService>();

        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString(ConfigKeys.Redis)!)
        );
        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}
