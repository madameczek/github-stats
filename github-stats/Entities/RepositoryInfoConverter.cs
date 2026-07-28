using System.Text.Json;
using System.Text.Json.Serialization;

namespace github_stats.Entities;

public class RepositoryInfoConverter : JsonConverter<RepositoryInfo>
{
    public override RepositoryInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        return new RepositoryInfo
        {
            Id = root.GetProperty("id").GetInt64(),
            Name = root.GetProperty("name").GetString() ?? string.Empty,
            Owner = root.GetProperty("owner").GetProperty("login").GetString() ?? string.Empty,
            StargazersCount = root.GetProperty("stargazers_count").GetInt64(),
            WatchersCount = root.GetProperty("watchers_count").GetInt64(),
            ForksCount = root.GetProperty("forks_count").GetInt64(),
            Size = root.GetProperty("size").GetInt64(),
        };
    }

    public override void Write(Utf8JsonWriter writer, RepositoryInfo value, JsonSerializerOptions options)
    {
        throw new NotImplementedException();
    }
}
