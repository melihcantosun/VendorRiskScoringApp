namespace VendorRisk.Application.Contracts.Vendors;

public sealed record AssessVendorRiskResponse(
    int VendorId,
    double Score,
    string Level,
    IReadOnlyList<DimensionRiskDto> Dimensions,
    IReadOnlyList<string> SimilarityReasons
);

public sealed record DimensionRiskDto(
    string Dimension,
    double Score,
    string Level,
    IReadOnlyList<string> Reasons
);
