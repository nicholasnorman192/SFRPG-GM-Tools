using GmTools.Shared.Infrastructure;
using Microsoft.Extensions.Hosting;

namespace GmTools.Repository;

public static class DependencyInjection
{
	public static void AddRepositoryServices(this IHostApplicationBuilder app)
	{
		app.AddServicesForAssembly(typeof(DependencyInjection).Assembly);
	}
}
