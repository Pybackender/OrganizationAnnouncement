using System.Net;

namespace OrganizationAnnouncement.Application.Common.Exceptions;

public class ForbiddenException : BaseException
{
    public ForbiddenException(string message)
        : base(message, (int)HttpStatusCode.Forbidden)
    {
    }
}