using MediatR;
using VendorRisk.Application.Common;

namespace VendorRisk.Application.Vendors.Commands.UpdateVendor;

public sealed record UpdateVendorCommand(
    int VendorId,
    string? Name,
    int FinancialHealth,
    int SlaUptime,
    int MajorIncidentsLast12M,
    IReadOnlyList<string> SecurityCerts,
    bool ContractValid,
    bool PrivacyPolicyValid,
    bool PentestReportValid
) : IRequest<AppResult<int>>;
