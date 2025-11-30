using Moq;
using VendorRisk.Application.Vendors.Queries.GetVendorById;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Application.Common.Cache;

namespace VendorRisk.Tests.Application.Vendors.Queries;

public sealed class GetVendorByIdQueryHandlerTests
{
    private readonly Mock<IVendorRepository> _vendorRepo = new();
    private readonly Mock<ICacheService> _cache = new();

    private GetVendorByIdQueryHandler CreateHandler() => new(_vendorRepo.Object, _cache.Object);

    [Fact]
    public async Task Handle_ShouldFail_WhenVendorNotFound()
    {
        var handler = CreateHandler();
        _vendorRepo
            .Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(null));

        var result = await handler.Handle(new GetVendorByIdQuery(42), CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal("VENDOR_NOT_FOUND", result.ErrorCode);
        _vendorRepo.Verify(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldMapVendor_WhenFound()
    {
        _cache
            .Setup(c => c.GetAsync<VendorDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((VendorDto?)null);

        var profile = VendorProfile.Create(
            financialHealth: 85,
            slaUptime: 97,
            majorIncidentsLast12M: 1,
            securityCerts: new[] { "ISO27001", "SOC2" },
            contractValid: true,
            privacyPolicyValid: true,
            pentestReportValid: false
        ).Value!;

        var vendor = Vendor.Create("Acme", profile).Value!;
        typeof(Vendor).GetProperty(nameof(Vendor.Id))!
            .SetValue(vendor, 7);

        _vendorRepo
            .Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(vendor));

        var handler = CreateHandler();

        var result = await handler.Handle(new GetVendorByIdQuery(7), CancellationToken.None);

        Assert.True(result.Success);
        _cache.Verify(c => c.SetAsync(
            It.IsAny<string>(),
            It.IsAny<VendorDto>(),
            It.IsAny<TimeSpan>(),
            It.IsAny<CancellationToken>()), Times.Once);
        var dto = Assert.IsType<VendorDto>(result.Value);
        Assert.Equal(7, dto.Id);
        Assert.Equal("Acme", dto.Name);
        Assert.Equal(85, dto.FinancialHealth);
        Assert.Equal(97, dto.SlaUptime);
        Assert.Equal(1, dto.MajorIncidentsLast12M);
        Assert.Contains("ISO27001", dto.SecurityCerts);
        Assert.True(dto.ContractValid);
        Assert.True(dto.PrivacyPolicyValid);
        Assert.False(dto.PentestReportValid);

        _vendorRepo.Verify(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>()), Times.Once);
    }
}
