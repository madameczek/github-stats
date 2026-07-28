using github_stats.Models;
using github_stats.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace github_stats.EndpointHandlers;

public static class GetRepositoriesStatsHandler
{
    public static async Task<Results<ProblemHttpResult, BadRequest<string>, NotFound<string>, Ok<OwnerStatsDTO>>> 
        GetPublicRepositoriesStatsByOwnerAsync(
        [FromServices] IGitHubService gitHubService,
        [FromServices] IStatsService statsService,
        [FromRoute] string owner)
    {
        try
        {
            var repositoryInfo = await gitHubService.GetPublicRepositoriesByOwnerAsync(owner);
            var result = statsService.CalculateStats(repositoryInfo, owner);
            return TypedResults.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            return ex.StatusCode switch
            {
                System.Net.HttpStatusCode.NotFound => TypedResults.NotFound($"User {owner} not found"),
                System.Net.HttpStatusCode.BadRequest => TypedResults.BadRequest($"Bad request for user {owner}"),
                _ => TypedResults.Problem($"An error occurred while processing the request: {ex.Message}"),
            };
        }
        catch (Exception ex)
        {
            return TypedResults.Problem($"An error occurred while processing the request: {ex.Message}");
        }
    }

    public static async Task<Results<UnauthorizedHttpResult, ProblemHttpResult, BadRequest, NotFound, Ok<OwnerStatsDTO>>>
    GetAllRepositoriesStatsByOwnerAsync(
    [FromServices] IGitHubService gitHubService,
    [FromServices] IStatsService statsService)
    {
        try
        {
            var repositoryInfo = await gitHubService.GetAllRepositoriesByOwnerAsync();
            var result = statsService.CalculateStats(repositoryInfo, repositoryInfo.FirstOrDefault()?.Owner ?? string.Empty);
            return TypedResults.Ok(result);
        }
        catch (HttpRequestException ex)
        {
            return ex.StatusCode switch
            {
                System.Net.HttpStatusCode.NotFound => TypedResults.NotFound(),
                System.Net.HttpStatusCode.BadRequest => TypedResults.BadRequest(),
                System.Net.HttpStatusCode.Unauthorized => TypedResults.Unauthorized(),
                _ => TypedResults.Problem($"An error occurred while processing the request: {ex.Message}"),
            };
        }
        catch (Exception ex)
        {
            return TypedResults.Problem($"An error occurred while processing the request: {ex.Message}");
        }
    }
}
