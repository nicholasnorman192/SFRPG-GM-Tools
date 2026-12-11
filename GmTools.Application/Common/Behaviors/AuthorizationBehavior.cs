using GmTools.Application.Common.Exceptions;
using GmTools.Application.Common.Interfaces;
using GmTools.Application.Common.Security;
using MediatR;
using System.Reflection;

namespace GmTools.Application.Common.Behaviors;

public class AuthorizationBehaviour<TRequest, TResponse>(IUser user, IIdentityService identityService)
	: IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
	private readonly IUser user = user;
	private readonly IIdentityService identityService = identityService;

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		var authorizeAttributes = request.GetType().GetCustomAttributes<AuthorizeAttribute>();

		if (authorizeAttributes.Any())
		{
			if (string.IsNullOrEmpty(user.ID))
			{
				throw new UnauthorizedAccessException();
			}

			// Role-based authorization
			var authorizeAttributesWithRoles = authorizeAttributes.Where(a => !string.IsNullOrWhiteSpace(a.Roles));

			if (authorizeAttributesWithRoles.Any())
			{
				var authorized = false;

				foreach (var roles in authorizeAttributesWithRoles.Select(a => a.Roles.Split(',')))
				{
					foreach (var role in roles)
					{
						var isInRole = user.Roles?.Any(x => role == x) ?? false;
						if (isInRole)
						{
							authorized = true;
							break;
						}
					}
				}

				// Must be a member of at least one role in roles
				if (!authorized)
				{
					throw new ForbiddenAccessException();
				}
			}

			// Policy-based authorization
			var authorizeAttributesWithPolicies = authorizeAttributes.Where(a => !string.IsNullOrWhiteSpace(a.Policy));
			if (authorizeAttributesWithPolicies.Any())
			{
				foreach (var policy in authorizeAttributesWithPolicies.Select(a => a.Policy))
				{
					var authorized = await identityService.AuthorizeAsync(user.ID, policy);

					if (!authorized)
					{
						throw new ForbiddenAccessException();
					}
				}
			}
		}

		return await next(cancellationToken);
	}
}
