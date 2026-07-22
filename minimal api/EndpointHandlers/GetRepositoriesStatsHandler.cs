using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using minimal_api.Models;
using minimal_api.Services;

namespace minimal_api.EndpointHandlers;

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
}
