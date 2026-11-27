using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace DmTools.Application;

public static class DependencyInjection
{
	public static void AddApplicationServices(this IHostApplicationBuilder builder)

	{
		builder.Services.AddAutoMapper(cfg =>
			cfg.AddMaps(Assembly.GetExecutingAssembly()));

		builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
	}
}