using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;

public class GetOrganizationUnitByIdQuery : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries.GetOrganizationUnitById.GetOrganizationUnitByIdQueryResponse>
{
    public int Id { get; set; }
}
