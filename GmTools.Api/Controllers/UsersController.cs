using GmTools.Data.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class UsersController(SignInManager<AppUser> signInManager) : ControllerBase
{
	private readonly SignInManager<AppUser> signInManager = signInManager;

	[EndpointSummary("Log out")]
	[EndpointDescription("Logs out the current user by clearing the authentication cookie.")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public async Task<Results<Ok, UnauthorizedHttpResult>> Logout([FromBody] object empty)
	{
		if (empty is not null)
		{
			await signInManager.SignOutAsync();
			return TypedResults.Ok();
		}

		return TypedResults.Unauthorized();
	}
}
