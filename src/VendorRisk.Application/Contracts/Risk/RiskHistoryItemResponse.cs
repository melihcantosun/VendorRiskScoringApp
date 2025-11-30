using VendorRisk.Application.Contracts.Vendors;

namespace VendorRisk.Application.Contracts.Risk;

public sealed record RiskHistoryItemResponse(
    int AssessmentId,
    double Score,
    string Level,
    DateTime CalculatedAt,
    IReadOnlyList<DimensionRiskDto> Dimensions,
    IReadOnlyList<string> GlobalReasons);
