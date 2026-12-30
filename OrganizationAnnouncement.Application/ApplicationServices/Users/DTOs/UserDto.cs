using System.ComponentModel.DataAnnotations;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

}