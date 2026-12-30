using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetAllOrganizationUnits;

public class GetAllOrganizationUnitsQueryResponse : List<OrganizationUnitDto>
{
    public GetAllOrganizationUnitsQueryResponse(
        IEnumerable<OrganizationUnitDto> organizationUnits)
        : base(organizationUnits)
    {
    }
}
