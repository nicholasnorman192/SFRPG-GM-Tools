using DmTools.Shared.Infrastructure;
using Microsoft.Extensions.Hosting;

namespace DmTools.Repository;

public static class DependencyInjection
{
	public static void AddRepositoryServices(this IHostApplicationBuilder app)
	{
		app.AddServicesForAssembly(typeof(DependencyInjection).Assembly);
	}
}
