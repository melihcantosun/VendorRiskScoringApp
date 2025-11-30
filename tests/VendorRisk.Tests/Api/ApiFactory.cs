using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Infrastructure.Persistence;
using StackExchange.Redis;

namespace VendorRisk.Tests.Api;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<VendorDbContext>));
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<VendorDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            var cacheDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ICacheService));
            if (cacheDescriptor is not null)
            {
                services.Remove(cacheDescriptor);
            }

            var multiplexerDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(StackExchange.Redis.IConnectionMultiplexer));
            if (multiplexerDescriptor is not null)
            {
                services.Remove(multiplexerDescriptor);
            }

            services.AddSingleton<ICacheService, InMemoryCacheService>();
        });
    }
}

internal sealed class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, object> _store = new();

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (_store.TryGetValue(key, out var value) && value is T typed)
            return Task.FromResult<T?>(typed);

        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        _store[key] = value!;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _store.Remove(key);
        return Task.CompletedTask;
    }
}
