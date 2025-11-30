using VendorRisk.Application.Common;
using MediatR;

namespace VendorRisk.Application.Vendors.Commands.CreateVendor;

public sealed record CreateVendorCommand(
    string Name,
    int FinancialHealth,
    int SlaUptime,
    int MajorIncidentsLast12M,
    IReadOnlyList<string> SecurityCerts,
    bool ContractValid,
    bool PrivacyPolicyValid,
    bool PentestReportValid
) : IRequest<AppResult<int>>;
