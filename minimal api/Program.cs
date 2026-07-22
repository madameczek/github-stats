using minimal_api.EndpointHandlers;
using minimal_api.Extensions;
using minimal_api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddGitHubService(new Uri(builder.Configuration["GitHubSettings:BaseApiUrl"]!));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/repositories/{owner}", GetRepositoriesStatsHandler.GetPublicRepositoriesStatsByOwnerAsync)
    .WithName("GetUserRepositoriesStats")
    .WithDescription("Get stats of Github repos of a user");

app.Run();
