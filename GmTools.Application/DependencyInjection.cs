using FluentValidation;
using GmTools.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace GmTools.Application;

public static class DependencyInjection
{
	public static void AddApplicationServices(this IHostApplicationBuilder builder, params Assembly[] assemblies)
	{
		var allAssemblies = assemblies.Prepend(Assembly.GetExecutingAssembly()).ToArray();

		builder.Services.AddAutoMapper(cfg => cfg.AddMaps(allAssemblies));
		builder.Services.AddValidatorsFromAssemblies(allAssemblies);

		builder.Services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssemblies(allAssemblies);
			cfg.AddOpenRequestPreProcessor(typeof(LoggingBehaviour<>));
			cfg.AddOpenBehavior(typeof(UnhandledExceptionBehaviour<,>));
			cfg.AddOpenBehavior(typeof(AuthorizationBehaviour<,>));
			cfg.AddOpenBehavior(typeof(ValidationBehaviour<,>));
			cfg.AddOpenBehavior(typeof(PerformanceBehaviour<,>));
		});
	}
}