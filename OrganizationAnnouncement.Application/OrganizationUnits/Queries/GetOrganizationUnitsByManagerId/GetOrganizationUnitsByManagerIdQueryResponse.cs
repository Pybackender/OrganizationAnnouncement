using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;

public class GetOrganizationUnitsByManagerIdQueryResponse : List<OrganizationUnitDto>
{
    public GetOrganizationUnitsByManagerIdQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
