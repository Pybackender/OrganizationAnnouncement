using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Commands;

public class CreateOrganizationUnitCommand : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs.CreateOrganizationUnitDto>
{
    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public int? ManagerUserId { get; set; }
}
