using DmTools.Repository;
using DmTools.Shared.Infrastructure;
using Microsoft.Extensions.Hosting;

namespace DmTools.Core;

public static class DependencyInjection
{
	public static void AddCoreServices(this IHostApplicationBuilder app)
	{
		app.AddRepositoryServices();
		app.AddServicesForAssembly(typeof(DependencyInjection).Assembly);
	}
}
