using System.Text;

using FluentValidation;
using FluentValidation.AspNetCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;

using OrganizationAnnouncement.Api.ExceptionHandling;

using OrganizationAnnouncement.Application.Common.Interfaces;
using OrganizationAnnouncement.Application.Users.Services;
using OrganizationAnnouncement.Application.Users.Settings;

using OrganizationAnnouncement.Application.Announcements.Commands.CreateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.DeleteAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UpdateAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.PublishAnnouncement;
using OrganizationAnnouncement.Application.Announcements.Commands.UnpublishAnnouncement;

using OrganizationAnnouncement.Application.Announcements.Queries.GetAllAnnouncements;
using OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById;

using OrganizationAnnouncement.Application.OrganizationUnits.Commands.CreateOrganizationUnit;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetAllOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitById;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetDescendantsOrganizationUnits;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.GetOrganizationUnitsByManagerId;
using OrganizationAnnouncement.Application.OrganizationUnits.Queries.CheckOrganizationUnitAccess;

using OrganizationAnnouncement.Application.Users.Commands.CreateUser;
using OrganizationAnnouncement.Application.Users.Queries.GetUserById;
using OrganizationAnnouncement.Application.Users.Queries.Login;

using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.Users.Repositories;

using OrganizationAnnouncement.Infrastructure.Persistence.Context;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Announcements;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.OrganizationUnits;
using OrganizationAnnouncement.Infrastructure.Persistence.Repositories.Users;
using OrganizationAnnouncement.Infrastructure.Persistence.UnitOfWorks;
using OrganizationAnnouncement.Infrastructure.Users.Services;
using OrganizationAnnouncement.Infrastructure.Security;
using OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;
using OrganizationAnnouncement.Application.Announcements.Queries.GetUnreadAnnouncementCount;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));



builder.Services.AddControllers();




builder.Services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
builder.Services.AddScoped<IOrganizationUnitRepository, OrganizationUnitRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();



builder.Services.AddScoped<CreateAnnouncementCommandHandler>();
builder.Services.AddScoped<UpdateAnnouncementCommandHandler>();
builder.Services.AddScoped<DeleteAnnouncementCommandHandler>();
builder.Services.AddScoped<PublishAnnouncementCommandHandler>();
builder.Services.AddScoped<UnpublishAnnouncementCommandHandler>();

builder.Services.AddScoped<CreateOrganizationUnitCommandHandler>();

builder.Services.AddScoped<CreateUserCommandHandler>();

builder.Services.AddScoped<MarkAnnouncementAsReadCommandHandler>();
builder.Services.AddScoped<GetUnreadAnnouncementCountQueryHandler>();

builder.Services.AddScoped<GetAllAnnouncementsQueryHandler>();
builder.Services.AddScoped<GetAnnouncementByIdQueryHandler>();

builder.Services.AddScoped<GetAllOrganizationUnitsQueryHandler>();
builder.Services.AddScoped<GetOrganizationUnitByIdQueryHandler>();
builder.Services.AddScoped<GetDescendantsOrganizationUnitsQueryHandler>();
builder.Services.AddScoped<GetOrganizationUnitsByManagerIdQueryHandler>();
builder.Services.AddScoped<CheckOrganizationUnitAccessQueryHandler>();

builder.Services.AddScoped<GetUserByIdQueryHandler>();
builder.Services.AddScoped<LoginQueryHandler>();

builder.Services.AddScoped<IAnnouncementReadRepository, AnnouncementReadRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAnnouncementCommandValidator>();

builder.Services.AddFluentValidationAutoValidation();



builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection("JwtSettings"))
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.SecretKey), "JWT SecretKey is required.")
    .Validate(settings => Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32, "JWT SecretKey must be at least 32 bytes.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "JWT Issuer is required.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "JWT Audience is required.")
    .Validate(settings => settings.ExpiryMinutes > 0, "JWT ExpiryMinutes must be greater than zero.")
    .ValidateOnStart();

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();


builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((options, settings) =>
    {
        var jwtSettings = settings.Value;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
            ),

            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();



builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


// Swagger

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description = "Enter your JWT token"
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});



var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
