using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace DmTools.Shared.Infrastructure;

public static class ServiceRegistrationHelper
{
	public static void AddServicesForAssembly(this IHostApplicationBuilder app, Assembly assembly)
	{
		var services = assembly
			.GetTypes()
			.Where(t => t is { IsAbstract: false, IsClass: true });

		foreach (var service in services)
		{
			var serviceInterface = service.GetInterface($"I{service.Name}");
			if (serviceInterface is not null)
			{
				app.Services.AddScoped(serviceInterface, service);
			}
		}
	}
}
