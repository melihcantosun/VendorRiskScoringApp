using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Common;

namespace VendorRisk.Application.Vendors.Commands.DeleteVendor;

public sealed class DeleteVendorCommandHandler
    : IRequestHandler<DeleteVendorCommand, AppResult>
{
    private readonly IVendorRepository _vendorRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteVendorCommandHandler(
        IVendorRepository vendorRepository,
        IUnitOfWork unitOfWork)
    {
        _vendorRepository = vendorRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AppResult> Handle(
        DeleteVendorCommand request,
        CancellationToken cancellationToken)
    {
        var vendor = await _vendorRepository.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult.Fail(
                ErrorCodes.VendorNotFound,
                string.Format(ErrorMessages.VendorNotFoundTemplate, request.VendorId));
        }

        await _vendorRepository.DeleteAsync(request.VendorId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AppResult.Ok();
    }
}
