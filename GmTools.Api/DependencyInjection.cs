using GmTools.Api.Infrastructure;
using GmTools.Api.Infrastructure.OperationTransformers;
using GmTools.Api.Services;
using GmTools.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GmTools.Api;

public static class DependencyInjection
{
	public static void AddWebServices(this IHostApplicationBuilder builder)
	{
		builder.Services.AddDatabaseDeveloperPageExceptionFilter();

		builder.Services.AddScoped<IUser, CurrentUserService>();

		builder.Services.AddHttpContextAccessor();

		builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

		builder.Services.Configure<ApiBehaviorOptions>(options =>
			options.SuppressModelStateInvalidFilter = true);

		builder.Services.AddEndpointsApiExplorer();

		builder.Services.AddControllers(o => o.Conventions.Add(new ApiPrefixConvention("api")));

		builder.Services.AddOpenApi(options =>
		{
			options.AddOperationTransformer<ApiExceptionOperationTransformer>();
			options.AddOperationTransformer<NullableQueryParameterOperationTransformer>();
			options.AddOperationTransformer<IdentityApiOperationTransformer>();
		});

		builder.Services.AddCors();
	}
}
