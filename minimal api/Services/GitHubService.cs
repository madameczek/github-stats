using Microsoft.Extensions.Options;
using minimal_api.Models;
using minimal_api.Settings;

namespace minimal_api.Services;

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
