using Ardalis.GuardClauses;
using DmTools.Core.Aliens.Interfaces;
using DmTools.Core.Aliens.Models;
using Microsoft.AspNetCore.Mvc;

namespace DmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class AliensController : ControllerBase
{
	private readonly IGetAliensServices getAliensServices;
	private readonly ILogger<AliensController> logger;

	public AliensController(IGetAliensServices getAliensServices, ILogger<AliensController> logger)
	{
		this.getAliensServices = getAliensServices;
		this.logger = logger;
	}

	[HttpGet(Name = "GetAliens")]
	[EndpointSummary("Get Aliens")]
	[EndpointDescription("Retrieves a list of aliens from the SFSRD.")]
	[ProducesResponseType<List<AlienDto>>(StatusCodes.Status200OK)]
	public async Task<IActionResult> Get(string? name, string? cr, string? type, string? environment, int offset, int limit)
	{
		Guard.Against.NegativeOrZero(limit, nameof(limit));
		Guard.Against.Negative(offset, nameof(offset));

		try
		{
			return Ok(await getAliensServices.GetAliensAsync(name, cr, type, environment, offset, limit));
		}
		catch (Exception ex)
		{
			logger.LogCritical(ex.Message + "An error occurred attempting to retrieve aliens. name({Name}) cr({Cr}) type({Type}) environment({Environment}) offset({Offset}) limit({Limit}).",
				name, 
				cr, 
				type, 
				environment, 
				offset, 
				limit);

			throw;
		}
	}
}