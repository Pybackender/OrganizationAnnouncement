using System.ComponentModel.DataAnnotations;

namespace OrganizationAnnouncement.Application.Announcements.DTOs;

public class CreateAnnouncementDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    [MaxLength(5000, ErrorMessage = "Content cannot exceed 5000 characters")]
    public string Content { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Invalid organization unit ID")]
    public int OrganizationUnitId { get; set; }
}