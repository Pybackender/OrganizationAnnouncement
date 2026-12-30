using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;

public class GetOrganizationUnitsByManagerIdQuery : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId.GetOrganizationUnitsByManagerIdQueryResponse>
{
    public int ManagerUserId { get; set; }
}
