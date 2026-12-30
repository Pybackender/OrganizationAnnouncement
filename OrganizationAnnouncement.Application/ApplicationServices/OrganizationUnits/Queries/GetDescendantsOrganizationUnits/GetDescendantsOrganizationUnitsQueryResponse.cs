using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;

public class GetDescendantsOrganizationUnitsQueryResponse : List<OrganizationUnitDto>
{
    public GetDescendantsOrganizationUnitsQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
