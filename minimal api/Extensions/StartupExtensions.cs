using minimal_api.Services;

namespace minimal_api.Extensions
{
    public static class StartupExtensions
    {
        public static IServiceCollection AddGitHubService(
            this IServiceCollection services,
            Uri baseApiUrl)
        {
            services.AddHttpClient<IGitHubService, GitHubService>(c =>
            {
                c.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");
                c.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
                c.DefaultRequestHeaders.Add("User-Agent", "Myapp");
                c.BaseAddress = baseApiUrl;
            });
            return services;
        }
    }
}