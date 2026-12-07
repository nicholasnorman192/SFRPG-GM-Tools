using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DmTools.Shared.Infrastructure;

public static class ServiceRegistrationHelper
{
	public static void AddServicesForAssembly(this IHostApplicationBuilder app, Assembly assembly)
	{
		var services = assembly
			.GetTypes()
			.Where(t => t is { IsAbstract: false, IsClass: true, IsNested: false, IsGenericTypeDefinition: false }
						&& !Attribute.IsDefined(t, typeof(CompilerGeneratedAttribute)));

		foreach (var service in services)
		{
			var serviceInterface = service.GetInterface($"I{service.Name}");
			// Only register interfaces declared in the same assembly (not e.g. System.Collections.IEnumerator)
			if (serviceInterface is not null && serviceInterface.Assembly == assembly)
			{
				app.Services.AddScoped(serviceInterface, service);
			}
		}
	}
}
