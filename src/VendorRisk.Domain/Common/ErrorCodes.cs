namespace VendorRisk.Domain.Common;

public static class ErrorCodes
{
    public const string NameRequired = "NAME_REQUIRED";
    public const string IncidentsInvalid = "INCIDENTS_INVALID";

    public const string VendorNotFound = "VENDOR_NOT_FOUND";
    public const string DbError = "DB_ERROR";
    public const string ValidationError = "VALIDATION_ERROR";
    public const string DomainError = "DOMAIN_ERROR";
    public const string UnexpectedError = "UNEXPECTED_ERROR";
    public const string RiskEvaluationFailed = "RISK_EVALUATION_FAILED";
    public const string RiskEngineError = "RISK_ENGINE_ERROR";
    public const string VendorCreateFailed = "VENDOR_CREATE_FAILED";
    public const string ProfileInvalid = "PROFILE_INVALID";
    public const string NoRiskData = "NO_RISK_DATA";
}
