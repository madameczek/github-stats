using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using minimal_api.EndpointHandlers;
using minimal_api.Extensions;
using minimal_api.Models;
using minimal_api.Services;
using minimal_api.Settings;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["KeyVault:VaultUri"]!),
    new DefaultAzureCredential());

builder.Services.Configure<GitHubSettings>(builder.Configuration.GetSection("GitHub"));
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddGitHubService(new Uri(builder.Configuration["GitHub:BaseApiUrl"]!));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => """
        The other endpoints return stats for GitHub repositories. 
        One endpoint returns stats for public repositories, 
        and another returns stats for all repositories of an authorized user. 
        Authorization occurs by github PAT stored in Azure Key Vault
        """)
    .WithName("GetDescription")
    .WithDescription("""
        The other endpoints return stats for GitHub repositories. 
        One endpoint returns stats for public repositories, 
        and another returns stats for all repositories of an authorized user. 
        Authorization occurs by github PAT stored in Azure Key Vault
        """);

app.MapGet("/repositories/{owner}", GetRepositoriesStatsHandler.GetPublicRepositoriesStatsByOwnerAsync)
    .WithName("GetUserPublicRepositoriesStats")
    .WithDescription("Get stats of public Github repos of a user");

app.MapGet("/allrepositories", GetRepositoriesStatsHandler.GetAllRepositoriesStatsByOwnerAsync)
    .WithName("GetAllUserRepositoriesStats")
    .WithDescription("Get stats of all Github repos of an authorized user, both public and private. Requires valid Github access token. Token identifies a user")
    .Produces<OwnerStatsDTO>(200)
    .Produces(404)
    .Produces(400)
    .Produces(401);

app.Run();
