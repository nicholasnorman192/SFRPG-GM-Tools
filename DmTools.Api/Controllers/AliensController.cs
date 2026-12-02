using Microsoft.AspNetCore.Mvc;

namespace DmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class AliensController : ControllerBase
{
	[HttpGet(Name = "GetAliens")]
	[EndpointSummary("Get Aliens")]
	[EndpointDescription("Retrieves a list of aliens from the SFSRD.")]
	public IActionResult Get(string name, string cr, string type, string environment, int offset, int limit)
	{
		return Ok();
	}
}