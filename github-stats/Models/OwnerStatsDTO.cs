namespace github_stats.Models;

public class OwnerStatsDTO
{
    public required string Owner { get; set; }
    public IDictionary<char, int> Letters { get; set; } = null!;
    public double AvgStargazers { get; set; }
    public double AvgWatchers { get; set; }
    public double AvgForks { get; set; }
    public double AvgSize { get; set; }
}
