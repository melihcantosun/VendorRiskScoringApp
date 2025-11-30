namespace VendorRisk.Application.Common.Cache;

public static class CacheKeys
{
    public static string Vendor(int vendorId) => $"vendor:{vendorId}";
    public static string VendorRisk(int vendorId) => $"vendor:{vendorId}:risk:latest";
    public static string VendorRiskHistory(int vendorId) => $"vendor:{vendorId}:risk-history";
}
