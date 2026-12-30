using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Queries;

public class CheckOrganizationUnitAccessQuery : IRequest<bool>
{
    public int OrganizationUnitId { get; set; }
}
