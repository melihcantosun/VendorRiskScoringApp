using Moq;
using VendorRisk.Application.Vendors.Commands.EvaluateVendorRisk;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Common;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using VendorRisk.Application.Abstractions;

namespace VendorRisk.Tests.Application.Vendors.Commands;

public sealed class EvaluateVendorRiskCommandHandlerTests
{
    private readonly Mock<IVendorRepository> _vendorRepositoryMock = new();
    private readonly Mock<IRiskEngine> _riskEngineMock = new();
    private readonly Mock<IRiskAssessmentRepository> _riskRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ILogger<EvaluateVendorRiskCommandHandler>> _loggerMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly Mock<ISeasonalAdjustmentService> _seasonalMock = new();

    private EvaluateVendorRiskCommandHandler CreateHandler()
    {
        _seasonalMock
            .Setup(s => s.AdjustDimensions(It.IsAny<DimensionRisk[]>()))
            .Returns<DimensionRisk[]>(d => d);

        _seasonalMock
            .Setup(s => s.AdjustFinalScore(It.IsAny<RiskScore>()))
            .Returns<RiskScore>(s => s);

        return new EvaluateVendorRiskCommandHandler(
            _vendorRepositoryMock.Object,
            _riskEngineMock.Object,
            _riskRepoMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object,
            _cacheMock.Object,
            _seasonalMock.Object
        );
    }

    [Fact]
    public async Task Handle_ShouldReturnFail_WhenVendorNotFound()
    {
        var command = new EvaluateVendorRiskCommand(123);

        _vendorRepositoryMock
            .Setup(x => x.GetByIdAsync(123, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(null));

        var handler = CreateHandler();

        var result = await handler.Handle(command, default);

        Assert.False(result.Success);
        Assert.Equal("VENDOR_NOT_FOUND", result.ErrorCode);

        _riskEngineMock.Verify(
            x => x.AssessVendor(It.IsAny<Vendor>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenRiskSuccessfullyEvaluated()
    {
        var vendor = Vendor.Create(
            "TechPlus",
            VendorProfile.Create(
                financialHealth: 80,
                slaUptime: 95,
                majorIncidentsLast12M: 1,
                securityCerts: new[] { "ISO27001" },
                contractValid: true,
                privacyPolicyValid: true,
                pentestReportValid: true
            ).Value!).Value!;

        _vendorRepositoryMock
            .Setup(x => x.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(vendor));

        var risk = RiskAssessment.Create(
            vendorId: 10,
            finalScore: new RiskScore(0.82),
            finalLevel: RiskLevel.Medium,
            dimensions: new[]
            {
                new DimensionRisk(RiskDimension.Financial, 0.85, RiskLevel.Medium, new[] { "Strong cash flow" }),
                new DimensionRisk(RiskDimension.Operational, 0.78, RiskLevel.Low, new[] { "Good SLA" })
            },
            globalReasons: new[] { "Vendor has moderate operational risk." }
        );

        _riskEngineMock
            .Setup(x => x.AssessVendor(vendor))
            .Returns(Result<RiskAssessment>.Success(risk));

        _riskRepoMock
            .Setup(x => x.AddAsync(It.IsAny<RiskAssessment>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _cacheMock
            .Setup(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var handler = CreateHandler();

        var result = await handler.Handle(new EvaluateVendorRiskCommand(10), default);

        Assert.True(result.Success);
        Assert.NotNull(result.Value);
        Assert.Equal(10, result.Value!.VendorId);
        Assert.Equal(0.82, result.Value.Score);
        Assert.Equal("Medium", result.Value.Level);

        Assert.Equal(2, result.Value.Dimensions.Count);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        _cacheMock.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_ShouldReturnFail_WhenRiskEvaluationThrows()
    {
        var vendor = Vendor.Create(
            "DataCorp",
            VendorProfile.Create(
                90, 98, 0, Array.Empty<string>(), true, true, true
            ).Value!).Value!;

        _vendorRepositoryMock
            .Setup(x => x.GetByIdAsync(77, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(vendor));

        _riskEngineMock
            .Setup(x => x.AssessVendor(It.IsAny<Vendor>()))
            .Returns(Result<RiskAssessment>.Failure("ERR", "Engine error"));

        var handler = CreateHandler();

        var result = await handler.Handle(new EvaluateVendorRiskCommand(77), default);

        Assert.False(result.Success);
        Assert.Equal("RISK_EVALUATION_FAILED", result.ErrorCode);
    }

    [Fact]
    public async Task Handle_ShouldReturnFail_WhenSavingRiskAssessmentThrows()
    {
        var vendor = Vendor.Create(
            "SkyNet",
            VendorProfile.Create(
                70, 90, 2, Array.Empty<string>(), true, true, true
            ).Value!).Value!;

        _vendorRepositoryMock
            .Setup(x => x.GetByIdAsync(12, It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult<Vendor?>(vendor));

        var risk = RiskAssessment.Create(
            12, new RiskScore(0.7), RiskLevel.Low,
            Enumerable.Empty<DimensionRisk>(),
            Enumerable.Empty<string>());

        _riskEngineMock
            .Setup(x => x.AssessVendor(vendor))
            .Returns(Result<RiskAssessment>.Success(risk));

        _riskRepoMock
            .Setup(x => x.AddAsync(It.IsAny<RiskAssessment>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("SQL error"));

        var handler = CreateHandler();

        var result = await handler.Handle(new EvaluateVendorRiskCommand(12), default);

        Assert.False(result.Success);
        Assert.Equal("DB_ERROR", result.ErrorCode);
    }
}
