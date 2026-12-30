using OrganizationAnnouncement.Api.Extensions;
using OrganizationAnnouncement.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApi(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeSqlAsync();
}

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeSqlAsync();
}

app.UseApi();

app.Run();
