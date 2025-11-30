using MediatR;
using VendorRisk.Application.Common;
using VendorRisk.Application.Contracts.Vendors;
using VendorRisk.Domain.Abstractions.Repositories;

namespace VendorRisk.Application.Vendors.Queries.GetVendors;

public sealed class GetVendorsQueryHandler
    : IRequestHandler<GetVendorsQuery, AppResult<IReadOnlyList<VendorListItemResponse>>>
{
    private readonly IVendorRepository _vendorRepository;

    public GetVendorsQueryHandler(IVendorRepository vendorRepository)
    {
        _vendorRepository = vendorRepository;
    }

    public async Task<AppResult<IReadOnlyList<VendorListItemResponse>>> Handle(
        GetVendorsQuery request,
        CancellationToken cancellationToken)
    {
        var vendors = await _vendorRepository.GetAllAsync(cancellationToken);

        var items = vendors
            .Select(v => new VendorListItemResponse(
                v.Id,
                v.Name,
                v.Profile.FinancialHealth.Value,
                v.Profile.SlaUptime.Value,
                v.Profile.MajorIncidentsLast12M,
                v.Profile.SecurityCerts.ToList(),
                v.Profile.Documents.ContractValid,
                v.Profile.Documents.PrivacyPolicyValid,
                v.Profile.Documents.PentestReportValid))
            .ToList();

        return AppResult<IReadOnlyList<VendorListItemResponse>>.Ok(items);
    }
}
