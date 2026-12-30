using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.Users.Queries;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Queries.Login;

public class LoginQueryValidator : AbstractValidator<LoginQuery>
{
    public LoginQueryValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username is required");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required");
    }
}
