using minimal_api.Models;

namespace minimal_api.Services;

public interface IGitHubService
{
    Task<IEnumerable<RepositoryInfo>> GetRepositoryInfoByOwnerAsync(string owner);
}

public class GitHubService(HttpClient httpClient) : IGitHubService
{

    public async Task<IEnumerable<RepositoryInfo>> GetRepositoryInfoByOwnerAsync(string owner) =>
        await httpClient.GetFromJsonAsync<List<RepositoryInfo>>($"users/{owner}/repos") ?? [];
}
