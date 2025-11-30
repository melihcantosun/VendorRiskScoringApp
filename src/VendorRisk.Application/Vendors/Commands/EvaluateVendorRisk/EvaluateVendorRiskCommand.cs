using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Vendors;

namespace VendorRisk.Application.Vendors.Commands.EvaluateVendorRisk;

public sealed record EvaluateVendorRiskCommand(int VendorId)
    : IRequest<AppResult<AssessVendorRiskResponse>>;
