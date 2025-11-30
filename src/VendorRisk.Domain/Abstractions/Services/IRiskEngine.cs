using VendorRisk.Domain.Common;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.Risk;

namespace VendorRisk.Domain.Abstractions.Services;

public interface IRiskEngine
{
    Result<RiskAssessment> AssessVendor(Vendor vendor);
}
