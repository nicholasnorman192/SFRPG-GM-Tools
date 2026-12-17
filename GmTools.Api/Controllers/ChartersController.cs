using GmTools.Application.Common.Interfaces;
using GmTools.Core.Charters.Models;
using GmTools.Core.Charters.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace GmTools.Api.Controllers;

[Authorize]
[Route("[controller]")]
[ApiController]
public class ChartersController(IUser user, IMediator mediator) : ControllerBase
{
	private readonly IUser user = user;
	private readonly IMediator mediator = mediator;

	[HttpGet(Name = "Get Charters For User")]
	[EndpointSummary("Get Charters For User")]
	[EndpointDescription("Retrieves a list of charters for the current logged in user.")]
	public async Task<Results<Ok<List<UserCharterDto>>, UnauthorizedHttpResult>> Get(CancellationToken ct)
	{
		var result = await mediator.Send(new GetChartersForUserRequest(user.ID!), ct);

		return TypedResults.Ok(result);
	}
}
