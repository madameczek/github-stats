using Microsoft.AspNetCore.Mvc;
using minimal_api.Extensions;
using minimal_api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGitHubService(new Uri(builder.Configuration["GitHubSettings:BaseApiUrl"]!));
builder.Services.AddTransient<IStatsService, StatsService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.MapGet("/repositories/{owner}", async ([FromRoute] string owner, IStatsService statsService) =>
    {
        var result = await statsService.GetRepositoryStatsByOwnerAsync(owner).ConfigureAwait(false);
        return result;
    })
    .WithName("GetUserRepositoriesStats")
    .WithDescription("Get stats of Github repos of a user")
    .WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}