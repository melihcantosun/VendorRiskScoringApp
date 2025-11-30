using VendorRisk.Domain.Risk;

namespace VendorRisk.Domain.Abstractions.Repositories;

public interface IRiskAssessmentRepository
{
    Task AddAsync(RiskAssessment assessment, CancellationToken cancellationToken = default);
    Task<RiskAssessment?> GetLatestForVendorAsync(int vendorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RiskAssessment>> GetHistoryForVendorAsync(int vendorId, CancellationToken cancellationToken = default);
}
