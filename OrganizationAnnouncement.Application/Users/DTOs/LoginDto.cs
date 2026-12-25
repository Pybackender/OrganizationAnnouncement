using System.ComponentModel.DataAnnotations;

namespace OrganizationAnnouncement.Application.Users.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "UserName is Required")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "password is Required")]
    public string Password { get; set; } = string.Empty;
}