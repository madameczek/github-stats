namespace minimal_api.Models
{
    public class RepositoryStats
    {
        public string Owner { get; set; }
        public IDictionary<char, int> Letters { get; set; }
        public double AvgStargazers { get; set; }
        public double AvgWatchers { get; set; }
        public double AvgForks { get; set; }
        public double AvgSize { get; set; }
    }
}
