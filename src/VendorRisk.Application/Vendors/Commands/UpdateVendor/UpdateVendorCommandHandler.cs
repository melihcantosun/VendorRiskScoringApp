using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Common.Cache;
using VendorRisk.Application.Common.Interfaces;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Common;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Application.Vendors.Commands.UpdateVendor;

public sealed class UpdateVendorCommandHandler
    : IRequestHandler<UpdateVendorCommand, AppResult<int>>
{
    private readonly IVendorRepository _vendorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cache;

    public UpdateVendorCommandHandler(
        IVendorRepository vendorRepository,
        IUnitOfWork unitOfWork,
        ICacheService cache)
    {
        _vendorRepository = vendorRepository;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<AppResult<int>> Handle(
        UpdateVendorCommand request,
        CancellationToken cancellationToken)
    {
        var vendor = await _vendorRepository.GetByIdAsync(request.VendorId, cancellationToken);

        if (vendor is null)
        {
            return AppResult<int>.Fail(
                ErrorCodes.VendorNotFound,
                $"Vendor {request.VendorId} not found.");
        }

        var profileResult = VendorProfile.Create(
            request.FinancialHealth,
            request.SlaUptime,
            request.MajorIncidentsLast12M,
            request.SecurityCerts,
            request.ContractValid,
            request.PrivacyPolicyValid,
            request.PentestReportValid);

        if (!profileResult.IsSuccess)
        {
            return AppResult<int>.Fail(
                profileResult.ErrorCode!,
                profileResult.ErrorMessage!);
        }

        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            var nameResult = vendor.UpdateName(request.Name);
            if (!nameResult.IsSuccess)
            {
                return AppResult<int>.Fail(
                    nameResult.ErrorCode!,
                    nameResult.ErrorMessage!);
            }
        }

        vendor.UpdateProfile(profileResult.Value!);

        await _vendorRepository.UpdateAsync(vendor, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cache.RemoveAsync(CacheKeys.Vendor(request.VendorId), cancellationToken);
        await _cache.RemoveAsync(CacheKeys.VendorRisk(request.VendorId), cancellationToken);
        await _cache.RemoveAsync(CacheKeys.VendorRiskHistory(request.VendorId), cancellationToken);

        return AppResult<int>.Ok(vendor.Id);
    }
}
