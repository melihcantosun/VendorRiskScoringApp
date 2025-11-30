using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Risk;
using Microsoft.EntityFrameworkCore;

namespace VendorRisk.Infrastructure.Persistence.Repositories;

public sealed class RiskAssessmentRepository : IRiskAssessmentRepository
{
    private readonly VendorDbContext _context;

    public RiskAssessmentRepository(VendorDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RiskAssessment assessment, CancellationToken cancellationToken = default)
    {
        await _context.RiskAssessments.AddAsync(assessment, cancellationToken);
    }

    public async Task<RiskAssessment?> GetLatestForVendorAsync(
     int vendorId,
     CancellationToken cancellationToken)
    {
        return await _context.RiskAssessments
            .Where(r => r.VendorId == vendorId)
            .OrderByDescending(r => r.CalculatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RiskAssessment>> GetHistoryForVendorAsync(
        int vendorId,
        CancellationToken cancellationToken)
    {
        return await _context.RiskAssessments
            .AsNoTracking()
            .Where(r => r.VendorId == vendorId)
            .OrderByDescending(r => r.CalculatedAt)
            .ToListAsync(cancellationToken);
    }
}
