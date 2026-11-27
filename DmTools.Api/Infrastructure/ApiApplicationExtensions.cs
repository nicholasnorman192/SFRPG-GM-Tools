using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DmTools.Api.Infrastructure
{
	public static class ApiApplicationExtensions
	{
		public static WebApplication MapEndpoints(this WebApplication app, Assembly assembly)
		{
			var endpointGroupTypes = assembly.GetExportedTypes()
				.Where(t => t is { IsAbstract: false, IsInterface: false }
						 && t.IsAssignableTo(typeof(ControllerBase))
						 && Attribute.IsDefined(t, typeof(ApiControllerAttribute)));

			foreach (var type in endpointGroupTypes)
			{
				var groupName = type.Name.Replace("controller", "", StringComparison.InvariantCultureIgnoreCase);
				var routePrefix = $"/api/{groupName}";
				app.MapGroup(routePrefix).WithTags(groupName);
			}

			return app;
		}
	}
}
