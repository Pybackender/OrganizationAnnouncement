namespace OrganizationAnnouncement.Application.OrganizationUnits.Commands;

public class CreateOrganizationUnitCommand
{
    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public int? ManagerUserId { get; set; }
}
