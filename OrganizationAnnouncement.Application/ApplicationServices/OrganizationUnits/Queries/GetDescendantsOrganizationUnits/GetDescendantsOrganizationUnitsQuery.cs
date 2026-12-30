using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;

public class GetDescendantsOrganizationUnitsQuery : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetDescendantsOrganizationUnits.GetDescendantsOrganizationUnitsQueryResponse>
{
    public int ParentId { get; set; }
}
