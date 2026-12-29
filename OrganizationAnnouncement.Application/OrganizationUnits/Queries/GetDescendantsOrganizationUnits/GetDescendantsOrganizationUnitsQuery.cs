using MediatR;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries;

public class GetDescendantsOrganizationUnitsQuery : IRequest<global::OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse>
{
    public int ParentId { get; set; }
}
