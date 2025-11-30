using MediatR;
using VendorRisk.Application.Common;

namespace VendorRisk.Application.Vendors.Commands.DeleteVendor;

public sealed record DeleteVendorCommand(int VendorId) : IRequest<AppResult>;
