using System.Text;
using minimal_api.Models;

namespace minimal_api.Services;

public interface IStatsService
{
    RepositoryStats CalculateStats(IEnumerable<RepositoryInfo> repositories, string owner);
}

public class StatsService() : IStatsService
{
    public RepositoryStats CalculateStats(IEnumerable<RepositoryInfo> repositories, string owner)
    {
        var repositoryCount = repositories.Count();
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
            AvgStargazers = totalStargazers/(double)repositoryCount,
            AvgWatchers = totalWatchers/(double)repositoryCount,
            AvgForks = totalForks/(double)repositoryCount,
            AvgSize = totalSize/(double)repositoryCount,
            Letters = letterCounter
        };
        return stats;
    }
}