using System.ComponentModel.DataAnnotations;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.DTOs;

public class CreateOrganizationUnitDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "ParentId must be greater than zero")]
    public int? ParentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "ManagerUserId must be greater than zero")]
    public int? ManagerUserId { get; set; }
}