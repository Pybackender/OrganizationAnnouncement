using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetAllOrganizationUnits;

public class GetAllOrganizationUnitsQueryResponse : List<OrganizationUnitDto>
{
    public GetAllOrganizationUnitsQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
