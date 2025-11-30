using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Vendors.Commands.CreateVendor;
using VendorRisk.Domain.Abstractions.Repositories;
using VendorRisk.Domain.Entities;
using VendorRisk.Domain.ValueObjects;
using VendorRisk.Domain.Common;

public sealed class CreateVendorCommandHandler
    : IRequestHandler<CreateVendorCommand, AppResult<int>>
{
    private readonly IVendorRepository _vendorRepo;
    private readonly IUnitOfWork _uow;

    public CreateVendorCommandHandler(IVendorRepository vendorRepo, IUnitOfWork uow)
    {
        _vendorRepo = vendorRepo;
        _uow = uow;
    }

    public async Task<AppResult<int>> Handle(
        CreateVendorCommand command,
        CancellationToken ct)
    {
        var profileResult = VendorProfile.Create(
            command.FinancialHealth,
            command.SlaUptime,
            command.MajorIncidentsLast12M,
            command.SecurityCerts,
            command.ContractValid,
            command.PrivacyPolicyValid,
            command.PentestReportValid
        );

        if (!profileResult.IsSuccess)
        {
            return AppResult<int>.Fail(
                profileResult.ErrorCode!,
                profileResult.ErrorMessage!
            );
        }

        var vendorResult = Vendor.Create(
            command.Name,
            profileResult.Value!
        );

        if (!vendorResult.IsSuccess)
        {
            return AppResult<int>.Fail(
                vendorResult.ErrorCode!,
                vendorResult.ErrorMessage!
            );
        }

        var vendor = vendorResult.Value!;

        try
        {
            await _vendorRepo.AddAsync(vendor, ct);
            await _uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            return AppResult<int>.Fail(
                ErrorCodes.DbError,
                string.Format(ErrorMessages.SaveVendorFailedTemplate, ex.Message));
        }

        return AppResult<int>.Ok(vendor.Id);
    }
}
