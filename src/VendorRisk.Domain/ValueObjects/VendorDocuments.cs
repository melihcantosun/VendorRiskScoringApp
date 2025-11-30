namespace VendorRisk.Domain.ValueObjects;

public sealed record VendorDocuments
{
    public bool ContractValid { get; }
    public bool PrivacyPolicyValid { get; }
    public bool PentestReportValid { get; }

    public VendorDocuments(
        bool contractValid,
        bool privacyPolicyValid,
        bool pentestReportValid)
    {
        ContractValid = contractValid;
        PrivacyPolicyValid = privacyPolicyValid;
        PentestReportValid = pentestReportValid;
    }
}
