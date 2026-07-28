using github_stats.EndpointHandlers;
using github_stats.Models;

namespace github_stats.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static void RegisterStatsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/repositories/{owner}", GetRepositoriesStatsHandler.GetPublicRepositoriesStatsByOwnerAsync)
            .WithTags("Repositories Stats")
            .WithName("GetUserPublicRepositoriesStats")
            .WithSummary("Get stats of public Github repos of a user")
            .WithDescription("""
                Get stats of public Github repos of a user. 
                Stats include average stargazers, watchers, forks, size, and letter frequency in repository names.
                """);

        endpoints.MapGet("/allrepositories", GetRepositoriesStatsHandler.GetAllRepositoriesStatsByOwnerAsync)
            .WithTags("Repositories Stats")
            .WithName("GetAllUserRepositoriesStats")
            .WithSummary("Get stats of all Github repos of an authorized user.")
            .WithDescription("Get stats of all Github repos of an authorized user, both public and private. Requires valid Github access token. Token identifies a user")
            .Produces<OwnerStatsDTO>(200)
            .Produces(404)
            .Produces(400)
            .Produces(401);
    }

    public static void RegisterDescriptionEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => """
                The other two endpoints return "stats" for GitHub repositories of a user. 
                Stats include average stargazers, watchers, forks, size, and letter frequency in repository names.
                /repositories/{owner} endpoint returns stats for public repositories, 
                and /allrepositories endpoint returns stats for all repositories of an authorized user. 
                Authorization occurs by github PAT stored in Azure Key Vault.
                """)
            .WithTags("Description")
            .WithName("GetDescription")
            .WithSummary("Hit this endpoint to get information about the API")
            .WithDescription("""
                The other two endpoints return "stats" for GitHub repositories of a user. 
                Stats include average stargazers, watchers, forks, size, and letter frequency in repository names.
                /repositories/{owner} endpoint returns stats for public repositories, 
                and /allrepositories endpoint returns stats for all repositories of an authorized user. 
                Authorization occurs by github PAT stored in Azure Key Vault.
                """);
    }
}
