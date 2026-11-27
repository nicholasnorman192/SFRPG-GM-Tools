using DmTools.Data.WeatherForecasts.Queries.GetWeatherForecasts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DmTools.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WeatherForecastsController : ControllerBase
{
	private static readonly string[] Summaries =
	[
		"Freezing", "Bracing", "Chilly", "Cool", "Mild",
			"Warm", "Balmy", "Hot", "Sweltering", "Scorching"
	];

	[HttpGet("/")]
	[EndpointSummary("Get Weather Forecasts")]
	[EndpointDescription("Retrieves a list of weather forecasts for the next few days.")]
	public IActionResult Get()
	{
		var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
		{
			Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
			TemperatureC = Random.Shared.Next(-20, 55),
			Summary = Summaries[Random.Shared.Next(Summaries.Length)]
		});

		return Ok(forecasts);
	}
}
