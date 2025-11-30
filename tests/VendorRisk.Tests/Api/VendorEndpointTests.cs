using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using VendorRisk.Application.Vendors.Commands.CreateVendor;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Domain.Entities;
using VendorRisk.Infrastructure.Persistence;
using Xunit;

namespace VendorRisk.Tests.Api;

public class VendorEndpointTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public VendorEndpointTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateVendor_ShouldReturnCreated()
    {
        var client = _factory.CreateClient();

        var command = new CreateVendorCommand(
            Name: "Acme",
            FinancialHealth: 80,
            SlaUptime: 95,
            MajorIncidentsLast12M: 0,
            SecurityCerts: new[] { "ISO27001" },
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: true);

        var response = await client.PostAsJsonAsync("/api/vendors", command);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetVendor_ShouldReturnNotFound_WhenMissing()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/vendors/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task EvaluateVendorRisk_ShouldReturnOk_WhenVendorExists()
    {
        var client = _factory.CreateClient();

        int vendorId;
        using (var scope = _factory.Services.CreateScope())
        {
            var ctx = scope.ServiceProvider.GetRequiredService<VendorDbContext>();
            var profile = VendorProfile.Create(70, 90, 1, new[] { "ISO27001" }, true, true, true).Value!;
            var vendor = Vendor.Create("Seed", profile).Value!;
            ctx.Vendors.Add(vendor);
            await ctx.SaveChangesAsync();
            vendorId = vendor.Id;
        }

        var response = await client.PostAsync($"/api/vendors/{vendorId}/risk/assess", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
