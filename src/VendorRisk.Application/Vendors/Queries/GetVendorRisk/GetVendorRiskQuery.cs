using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Vendors;

namespace VendorRisk.Application.Vendors.Queries.GetVendorRisk;

public sealed record GetVendorRiskQuery(int VendorId)
    : IRequest<AppResult<AssessVendorRiskResponse>>;
