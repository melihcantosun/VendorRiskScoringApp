using VendorRisk.Domain.Common;

namespace VendorRisk.Domain.ValueObjects;

public sealed record class VendorProfile
{
    public FinancialHealthScore FinancialHealth { get; init; }
    public SlaUptime SlaUptime { get; init; }
    public int MajorIncidentsLast12M { get; init; }
    public IReadOnlyList<string> SecurityCerts { get; init; }
    public VendorDocuments Documents { get; init; }

    protected VendorProfile() { }

    private VendorProfile(
        FinancialHealthScore financialHealth,
        SlaUptime slaUptime,
        int majorIncidentsLast12M,
        IReadOnlyList<string> securityCerts,
        VendorDocuments documents)
    {
        FinancialHealth = financialHealth;
        SlaUptime = slaUptime;
        MajorIncidentsLast12M = majorIncidentsLast12M;
        SecurityCerts = securityCerts;
        Documents = documents;
    }

    public static Result<VendorProfile> Create(
        int financialHealth,
        int slaUptime,
        int majorIncidentsLast12M,
        IEnumerable<string> securityCerts,
        bool contractValid,
        bool privacyPolicyValid,
        bool pentestReportValid)
    {
        if (majorIncidentsLast12M < 0)
        {
            return Result<VendorProfile>.Failure(
                ErrorCodes.IncidentsInvalid,
                ErrorMessages.IncidentsInvalid);
        }

        var profile = new VendorProfile(
            new FinancialHealthScore(financialHealth),
            new SlaUptime(slaUptime),
            majorIncidentsLast12M,
            securityCerts.ToArray(),
            new VendorDocuments(
                contractValid,
                privacyPolicyValid,
                pentestReportValid));

        return Result<VendorProfile>.Success(profile);
    }
}
