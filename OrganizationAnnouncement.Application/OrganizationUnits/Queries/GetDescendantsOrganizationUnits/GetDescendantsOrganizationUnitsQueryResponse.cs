using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;

public class GetDescendantsOrganizationUnitsQueryResponse : List<OrganizationUnitDto>
{
    public GetDescendantsOrganizationUnitsQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
