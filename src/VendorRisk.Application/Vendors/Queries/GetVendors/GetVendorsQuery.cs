using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Vendors;

namespace VendorRisk.Application.Vendors.Queries.GetVendors;

public sealed record GetVendorsQuery : IRequest<AppResult<IReadOnlyList<VendorListItemResponse>>>;
