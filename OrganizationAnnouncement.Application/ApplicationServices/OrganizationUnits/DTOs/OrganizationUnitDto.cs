namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

public class OrganizationUnitDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public int? ManagerUserId { get; set; }
}
