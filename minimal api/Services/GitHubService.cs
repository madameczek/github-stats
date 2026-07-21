using minimal_api.Models;

namespace minimal_api.Services;

public interface IGitHubService
{
    Task<IEnumerable<RepositoryInfo>> GetRepositoryInfosByOwnerAsync(string owner);
}

public class GitHubService(HttpClient httpClient) : IGitHubService
{
    public async Task<IEnumerable<RepositoryInfo>> GetRepositoryInfosByOwnerAsync(string owner)
    {
        var response = await httpClient.GetFromJsonAsync<List<RepositoryInfo>>($"users/{owner}/repos");
        return response;
    }
}
