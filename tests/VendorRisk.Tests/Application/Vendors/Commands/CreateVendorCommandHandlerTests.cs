using Moq;
using VendorRisk.Application.Vendors.Commands.CreateVendor;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Common;

namespace VendorRisk.Tests.Application.Vendors.Commands;

public sealed class CreateVendorCommandHandlerTests
{
    private readonly Mock<IVendorRepository> _vendorRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private CreateVendorCommandHandler CreateHandler()
    {
        return new CreateVendorCommandHandler(
            _vendorRepositoryMock.Object,
            _unitOfWorkMock.Object
        );
    }

    [Fact]
    public async Task Handle_ShouldCreateVendor_WhenInputIsValid()
    {
        var command = new CreateVendorCommand(
            Name: "TechPlus",
            FinancialHealth: 80,
            SlaUptime: 95,
            MajorIncidentsLast12M: 1,
            SecurityCerts: new[] { "ISO27001" },
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: false
        );

        _vendorRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = CreateHandler();

        var result = await handler.Handle(command, default);

        Assert.True(result.Success);

        _vendorRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenVendorProfileInvalid()
    {
        var command = new CreateVendorCommand(
            Name: "X Corp",
            FinancialHealth: 60,
            SlaUptime: 999,
            MajorIncidentsLast12M: 0,
            SecurityCerts: new string[] { },
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: true
        );

        var handler = CreateHandler();

        await Assert.ThrowsAsync<DomainException>(() => handler.Handle(command, default));

        _vendorRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldFail_WhenRepositoryThrows()
    {
        var command = new CreateVendorCommand(
            Name: "Test",
            FinancialHealth: 70,
            SlaUptime: 90,
            MajorIncidentsLast12M: 0,
            SecurityCerts: Array.Empty<string>(),
            ContractValid: true,
            PrivacyPolicyValid: true,
            PentestReportValid: true
        );

        _vendorRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB failure"));

        var handler = CreateHandler();

        var result = await handler.Handle(command, default);

        Assert.False(result.Success);
        Assert.Equal("DB_ERROR", result.ErrorCode);
    }
}
