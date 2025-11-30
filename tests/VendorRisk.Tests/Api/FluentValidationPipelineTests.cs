using System.Net;
using System.Net.Http.Json;
using VendorRisk.Application.Vendors.Commands.CreateVendor;

namespace VendorRisk.Tests.Api;

public class FluentValidationPipelineTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public FluentValidationPipelineTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreateVendor_WithEmptyName_ShouldReturnBadRequest()
    {
        var client = _factory.CreateClient();

        var command = new CreateVendorCommand(
            Name: "",
            FinancialHealth: 80,
            SlaUptime: 95,
            MajorIncidentsLast12M: 0,
            SecurityCerts: new[] { "ISO27001" },
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: true);

        var response = await client.PostAsJsonAsync("/api/vendors", command);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task EvaluateVendorRisk_WithZeroVendorId_ShouldReturnBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/vendors/0/risk/assess", content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
