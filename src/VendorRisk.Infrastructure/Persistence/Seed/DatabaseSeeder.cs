using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VendorRisk.Domain.Common;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder
{
    private readonly VendorDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(VendorDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Vendors.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Skipping seed; vendors already exist.");
            return;
        }

        var filePath = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seed", "SampleVendorData.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("SampleVendorData.json not found at {FilePath}", filePath);
            return;
        }

        SampleVendorData? data;

        try
        {
            var json = await File.ReadAllTextAsync(filePath, cancellationToken);
            data = JsonSerializer.Deserialize<SampleVendorData>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read or parse sample vendor data.");
            return;
        }

        if (data?.Vendors is null || data.Vendors.Count == 0)
        {
            _logger.LogWarning("SampleVendorData.json is empty or invalid.");
            return;
        }

        foreach (var vendorDto in data.Vendors)
        {
            try
            {
                var profileResult = VendorProfile.Create(
                    vendorDto.FinancialHealth,
                    vendorDto.SlaUptime,
                    vendorDto.MajorIncidents,
                    vendorDto.SecurityCerts ?? Enumerable.Empty<string>(),
                    vendorDto.Documents?.ContractValid ?? false,
                    vendorDto.Documents?.PrivacyPolicyValid ?? false,
                    vendorDto.Documents?.PentestReportValid ?? false);

                if (!profileResult.IsSuccess)
                {
                    _logger.LogWarning("Skipping vendor {Name} due to profile validation failure: {Error}", vendorDto.Name, profileResult.ErrorMessage);
                    continue;
                }

                var vendorResult = Vendor.Create(vendorDto.Name, profileResult.Value!);

                if (!vendorResult.IsSuccess)
                {
                    _logger.LogWarning("Skipping vendor {Name} due to vendor validation failure: {Error}", vendorDto.Name, vendorResult.ErrorMessage);
                    continue;
                }

                await _context.Vendors.AddAsync(vendorResult.Value!, cancellationToken);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Skipping vendor {Name} due to domain exception.", vendorDto.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while seeding vendor {Name}.", vendorDto.Name);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Sample vendor data seeded.");
    }

    private sealed record SampleVendorData(
        List<SeedVendor> Vendors);

    private sealed record SeedVendor(
        string Name,
        int FinancialHealth,
        int SlaUptime,
        [property: JsonPropertyName("majorIncidents")] int MajorIncidents,
        List<string> SecurityCerts,
        SeedDocuments Documents);

    private sealed record SeedDocuments(
        bool ContractValid,
        bool PrivacyPolicyValid,
        bool PentestReportValid);
}
