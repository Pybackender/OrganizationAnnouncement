using OrganizationAnnouncement.Domain.Users.Enums;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Services;

public interface ITokenService
{
    string GenerateToken(int userId, string username,UserRole role);
}