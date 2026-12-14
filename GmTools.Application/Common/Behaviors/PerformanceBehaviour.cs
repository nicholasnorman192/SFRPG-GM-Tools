using GmTools.Application.Common.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace GmTools.Application.Common.Behaviors;

public class PerformanceBehaviour<TRequest, TResponse>(
	ILogger<TRequest> logger,
	IUser user,
	IIdentityService identityService) : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private readonly Stopwatch timer = new();
	private readonly ILogger<TRequest> logger = logger;
	private readonly IUser user = user;
	private readonly IIdentityService identityService = identityService;

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		timer.Start();

		var response = await next(cancellationToken);

		timer.Stop();

		var elapsedMilliseconds = timer.ElapsedMilliseconds;

		if (elapsedMilliseconds > 500)
		{
			var requestName = typeof(TRequest).Name;
			var userId = user.ID ?? string.Empty;
			var userName = string.Empty;

			if (!string.IsNullOrEmpty(userId))
			{
				userName = await identityService.GetUserNameAsync(userId);
			}

			logger.LogWarning("BlankCleanArch Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) {@UserId} {@UserName} {@Request}",
				requestName, elapsedMilliseconds, userId, userName, request);
		}

		return response;
	}
}
