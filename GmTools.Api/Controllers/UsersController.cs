using GmTools.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GmTools.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class UsersController(SignInManager<AppUser> signInManager) : ControllerBase
{
	private readonly SignInManager<AppUser> signInManager = signInManager;

	[Authorize]
	[HttpPost(Name = "Logout")]
	[Tags("Users")]
	[EndpointSummary("Log out")]
	[EndpointDescription("Logs out the current user by clearing the authentication cookie.")]
	public async Task<Results<Ok, UnauthorizedHttpResult>> Logout()
	{
		await signInManager.SignOutAsync();
		return TypedResults.Ok();
	}
}
