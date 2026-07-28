using System.Text;
using github_stats.Entities;
using github_stats.Models;

namespace github_stats.Services;

public interface IStatsService
{
    OwnerStatsDTO CalculateStats(IEnumerable<RepositoryInfo> repositories, string owner);
}

public class StatsService() : IStatsService
{
    public OwnerStatsDTO CalculateStats(IEnumerable<RepositoryInfo> repositories, string owner)
    {
        var repositoryCount = repositories.Count();
        if (repositoryCount == 0)
            return new OwnerStatsDTO
            {
                Owner = owner,
                AvgStargazers = 0,
                AvgWatchers = 0,
                AvgForks = 0,
                AvgSize = 0,
                Letters = new Dictionary<char, int>()
            };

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

        var stats = new OwnerStatsDTO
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