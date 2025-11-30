namespace VendorRisk.Application.Contracts.Vendors;

public sealed record VendorDto(
    int Id,
    string Name,
    int FinancialHealth,
    int SlaUptime,
    int MajorIncidentsLast12M,
    IReadOnlyList<string> SecurityCerts,
    bool ContractValid,
    bool PrivacyPolicyValid,
    bool PentestReportValid
);
