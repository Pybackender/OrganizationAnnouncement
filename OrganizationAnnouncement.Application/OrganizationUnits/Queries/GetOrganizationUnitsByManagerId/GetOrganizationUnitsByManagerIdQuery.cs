using MediatR;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries;

public class GetOrganizationUnitsByManagerIdQuery : IRequest<global::OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId.GetOrganizationUnitsByManagerIdQueryResponse>
{
    public int ManagerUserId { get; set; }
}
