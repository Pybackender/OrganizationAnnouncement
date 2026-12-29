using MediatR;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Queries;

public class CheckOrganizationUnitAccessQuery : IRequest<bool>
{
    public int OrganizationUnitId { get; set; }
}
