using GmTools.Repository;
using GmTools.Shared.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GmTools.Core;

public static class DependencyInjection
{
	public static void AddCoreServices(this IHostApplicationBuilder app)
	{
		app.AddRepositoryServices();

		var assembly = typeof(DependencyInjection).Assembly;

		app.AddServicesForAssembly(assembly);
		app.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DependencyInjection).Assembly));
	}
}
