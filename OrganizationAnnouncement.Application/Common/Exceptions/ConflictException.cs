using System.Net;

namespace OrganizationAnnouncement.Application.Common.Exceptions;

public class ConflictException : BaseException
{
    public ConflictException(string message)
        : base(message, (int)HttpStatusCode.Conflict)
    {
    }
}