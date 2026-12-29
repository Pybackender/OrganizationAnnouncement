using MediatR;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries;

public class GetOrganizationUnitByIdQuery : IRequest<global::OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse>
{
    public int Id { get; set; }
}
