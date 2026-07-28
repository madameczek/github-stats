using github_stats.Settings;
using Microsoft.Extensions.Options;
using github_stats.Entities;

namespace github_stats.Services;

public interface IGitHubService
{
    Task<IEnumerable<RepositoryInfo>> GetPublicRepositoriesByOwnerAsync(string owner);
    Task<IEnumerable<RepositoryInfo>> GetAllRepositoriesByOwnerAsync();
}

public class GitHubService(HttpClient httpClient, IOptions<GitHubSettings> options) : IGitHubService
{

    public async Task<IEnumerable<RepositoryInfo>> GetPublicRepositoriesByOwnerAsync(string owner) =>
        await httpClient.GetFromJsonAsync<List<RepositoryInfo>>($"users/{owner}/repos") ?? [];

    public async Task<IEnumerable<RepositoryInfo>> GetAllRepositoriesByOwnerAsync()
    {
        httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {options.Value.Token}");
        var response = await httpClient.GetAsync($"user/repos");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<RepositoryInfo>>() ?? [];
    }
}
