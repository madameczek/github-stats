using System.Text;
using minimal_api.Models;

namespace minimal_api.Services
{
    public interface IStatsService
    {
        Task<RepositoryStats> GetRepositoryStatsByOwnerAsync(string owner);
    }
    
    public class StatsService : IStatsService
    {
        private readonly IGitHubService _gitHubService;

        public StatsService(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        public async Task<RepositoryStats> GetRepositoryStatsByOwnerAsync(string owner)
        {
            var repositories = (await _gitHubService.GetRepositoryInfosByOwnerAsync(owner))
                .ToArray();
            
            var totalStargazers = 0L;
            var totalWatchers = 0L;
            var totalForks = 0L;
            var totalSize = 0L;
            var concatenatedNames = new StringBuilder();
            
            foreach (var repository in repositories.ToArray())
            {
                totalStargazers += repository.StargazersCount;
                totalWatchers += repository.WatchersCount;
                totalForks += repository.ForksCount;
                totalSize += repository.Size;
                concatenatedNames.Append(repository.Name.ToLower());
            }

            var letterCounter = concatenatedNames.ToString()
                .OrderBy(c => c)
                .GroupBy(c => c)
                .Where(c => char.IsLetter(c.Key))
                .ToDictionary(letter => letter.Key, letter => letter.Count());

            var stats = new RepositoryStats
            {
                Owner = owner,
                AvgStargazers = totalStargazers/(double)repositories.Length,
                AvgWatchers = totalWatchers/(double)repositories.Length,
                AvgForks = totalForks/(double)repositories.Length,
                AvgSize = totalSize/(double)repositories.Length,
                Letters = letterCounter
            };
            return stats;
        }
    }
}