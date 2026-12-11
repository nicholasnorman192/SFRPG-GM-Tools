using MediatR;
using Microsoft.Extensions.Logging;

namespace GmTools.Application.Common.Behaviors;

public class UnhandledExceptionBehaviour<TRequest, TResponse>(ILogger<TRequest> logger) : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private readonly ILogger<TRequest> logger = logger;

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		try
		{
			return await next(cancellationToken);
		}
		catch (Exception ex)
		{
			var requestName = typeof(TRequest).Name;

			logger.LogError(ex, "BlankCleanArch Request: Unhandled Exception for Request {Name} {@Request}", requestName, request);

			throw;
		}
	}
}
