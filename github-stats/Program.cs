using Azure.Identity;
using github_stats.Extensions;
using github_stats.Services;
using github_stats.Settings;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["KeyVault:VaultUri"]!),
    new DefaultAzureCredential());
builder.Services.Configure<GitHubSettings>(builder.Configuration.GetSection("GitHub"));
builder.Services.AddScoped<IStatsService, StatsService>();
builder.Services.AddGitHubService(new Uri(builder.Configuration["GitHub:BaseApiUrl"]!));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.RegisterStatsEndpoints();
app.RegisterDescriptionEndpoint();

app.Run();
