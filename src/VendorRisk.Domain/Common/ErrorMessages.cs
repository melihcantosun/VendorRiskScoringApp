namespace VendorRisk.Domain.Common;

public static class ErrorMessages
{
    public const string NameRequired = "Vendor name is required.";
    public const string IncidentsInvalid = "Major incidents cannot be negative.";
    public const string FinancialHealthRange = "Financial health must be between 0 and 100.";
    public const string SlaUptimeRange = "SLA uptime must be between 0 and 100.";
    public const string RiskScoreRange = "Risk score must be in [0,1].";

    public const string VendorNotFoundTemplate = "Vendor {0} not found.";
    public const string VendorNotFound = "Vendor was not found.";
    public const string RiskEvaluationFailed = "Risk evaluation failed.";
    public const string RiskAssessmentFailed = "Risk assessment failed.";
    public const string SaveVendorFailedTemplate = "Failed to save vendor: {0}";
    public const string SaveRiskAssessmentFailedTemplate = "Failed to save risk assessment: {0}";
    public const string NoRiskData = "Vendor has no calculated risk assessment yet.";
    public const string UnexpectedError = "An unexpected error occurred.";
    public const string DatabaseOperationFailed = "Database operation failed.";
    public const string ValidationErrorOccurred = "Validation error occurred.";
    public const string DomainErrorOccurred = "Domain error occurred.";
    public const string MigrationOrSeedFailed = "An error occurred while migrating or seeding the database.";
}
