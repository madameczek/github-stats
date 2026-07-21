using Microsoft.AspNetCore.Mvc;
using minimal_api.Extensions;
using minimal_api.Models;
using minimal_api.Services;

var builder = WebApplication.CreateBuilder(args);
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

app.MapGet("/repositories/{owner}", 
    async ([FromRoute] string owner,
    IGitHubService gitHubService) =>
    {
        try
        {
            var repositoryInfo = await gitHubService.GetRepositoryInfosByOwnerAsync(owner);
            var statsService = new StatsService();
            var result = statsService.CalculateStats(repositoryInfo, owner);
            return Results.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            return ex.StatusCode switch
            {
                System.Net.HttpStatusCode.NotFound => Results.NotFound($"User {owner} not found"),
                System.Net.HttpStatusCode.BadRequest => Results.BadRequest($"Bad request for user {owner}"),
                _ => Results.Problem($"An error occurred while processing the request: {ex.Message}"),
            };
        }
        catch (Exception ex)
        {
            return Results.Problem($"An error occurred while processing the request: {ex.Message}");
        }

    })
    .WithName("GetUserRepositoriesStats")
    .WithDescription("Get stats of Github repos of a user");

app.Run();
