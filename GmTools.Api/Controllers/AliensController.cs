using GmTools.Core.Aliens.Models;
using GmTools.Core.Aliens.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class AliensController(IMediator mediator) : ControllerBase
{
	private readonly IMediator mediator = mediator;

	[HttpGet(Name = "GetAliens")]
	[EndpointSummary("Get Aliens")]
	[EndpointDescription("Retrieves a list of aliens from the SFSRD.")]
	[ProducesResponseType<List<AlienDto>>(StatusCodes.Status200OK)]
	public async Task<IActionResult> Get(string? name, string? cr, string? type, string? environment, int offset, int limit, CancellationToken ct)
	{
		var result = await mediator.Send(new GetAliensService(name, cr, type, environment, offset, limit), ct);

		return result is null ? BadRequest() : Ok(result);
	}
}