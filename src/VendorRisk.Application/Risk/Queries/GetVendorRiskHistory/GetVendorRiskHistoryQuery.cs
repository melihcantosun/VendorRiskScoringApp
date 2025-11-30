using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Risk;

namespace VendorRisk.Application.Risk.Queries.GetVendorRiskHistory;

public sealed record GetVendorRiskHistoryQuery(int VendorId)
    : IRequest<AppResult<IReadOnlyList<RiskHistoryItemResponse>>>;
