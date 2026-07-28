using System.Text.Json.Serialization;

namespace github_stats.Entities;

[JsonConverter(typeof(RepositoryInfoConverter))]
public class RepositoryInfo
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    public string Owner { get; set; } = string.Empty;

    [JsonPropertyName("stargazers_count")]
    public long StargazersCount { get; set; }
    
    [JsonPropertyName("watchers_count")]
    public long WatchersCount { get; set; }
    
    [JsonPropertyName("forks_count")]
    public long ForksCount { get; set; }
    
    [JsonPropertyName("size")]
    public long Size { get; set; }
}