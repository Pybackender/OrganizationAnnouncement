using MediatR;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Commands;

public class CreateOrganizationUnitCommand : IRequest<global::OrganizationAnnouncement.Application.OrganizationUnits.DTOs.CreateOrganizationUnitDto>
{
    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public int? ManagerUserId { get; set; }
}
