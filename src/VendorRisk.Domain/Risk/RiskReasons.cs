namespace VendorRisk.Domain.Risk;

public static class RiskReasons
{
    public const string FinancialHealthLow = "Financial health below 50.";
    public const string FinancialHealthStrong = "Financial health above 80.";

    public const string SlaBelowThreshold = "SLA uptime is below 95%.";
    public const string MultipleMajorIncidents = "More than 2 major incidents in the last 12 months.";

    public const string MissingIso = "Missing ISO27001 certification.";
    public const string FailedPenTest = "Latest penetration test failed.";
    public const string PrivacyPolicyExpired = "Privacy policy is expired.";
    public const string ContractInvalid = "Contract is missing or invalid.";
}
