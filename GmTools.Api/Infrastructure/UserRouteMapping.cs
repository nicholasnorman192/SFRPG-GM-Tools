using GmTools.Data.Entities;

namespace GmTools.Api.Infrastructure;

public static class UserRouteMapping
{
	public static WebApplication MapUserRoutes(this WebApplication app)
	{
		var group = app.MapGroup("api/Users").WithTags("Users");
		group.MapIdentityApi<AppUser>();

		return app;
	}
}
