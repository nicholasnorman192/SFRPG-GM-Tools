using GmTools.Data.Entities;

namespace GmTools.Api.Infrastructure;

public static class UserRouteRegistration
{
	public static WebApplication RegisterUserRoutes(this WebApplication app)
	{
		var group = app.MapGroup("api/Users").WithTags("Users");
		group.MapIdentityApi<AppUser>();

		return app;
	}
}
