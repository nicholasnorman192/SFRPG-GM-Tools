using DmTools.Data.WeatherForecasts.Queries.GetWeatherForecasts;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class WeatherForecastsController : ControllerBase
{
	private static readonly string[] Summaries =
	[
		"Freezing", "Bracing", "Chilly", "Cool", "Mild",
			"Warm", "Balmy", "Hot", "Sweltering", "Scorching"
	];

	[HttpGet(Name = "GetWeatherForecasts")]
	[EndpointSummary("Get Weather Forecasts")]
	[EndpointDescription("Retrieves a list of weather forecasts for the next few days.")]
	public ActionResult<IEnumerable<WeatherForecast>> Get()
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
