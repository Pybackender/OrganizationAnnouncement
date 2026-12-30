using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;

public class GetOrganizationUnitsByManagerIdQueryResponse : List<OrganizationUnitDto>
{
    public GetOrganizationUnitsByManagerIdQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
