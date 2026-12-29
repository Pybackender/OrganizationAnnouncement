using System.Net;

namespace OrganizationAnnouncement.Application.Common.Exceptions;

public class BadRequestException : BaseException
{
    public BadRequestException(string message)
        : base(message, (int)HttpStatusCode.BadRequest)
    {
    }
}