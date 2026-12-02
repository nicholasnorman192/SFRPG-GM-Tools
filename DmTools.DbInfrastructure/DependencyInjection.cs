using Ardalis.GuardClauses;
using DmTools.Application.Common.Interfaces;
using DmTools.DbInfrastructure.Database;
using DmTools.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DmTools.DbInfrastructure;

public static class DependencyInjection
{
	public static void AddDbInfrastructureServices(this IHostApplicationBuilder builder)
	{
		var connectionString = builder.Configuration.GetConnectionString(Constants.Services.Database);
		Guard.Against.Null(connectionString, message: $"Connection string '{Constants.Services.Database}' not found.");

		builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
		{
			options.UseSqlite(connectionString);
			options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
		});

		builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

		builder.Services.AddScoped<ApplicationDbContextInitialiser>();

		//TODO Normie 12/2/2026 - Uncomment if users added
		//builder.Services.AddAuthorizationBuilder();

		//builder.Services
		//	.AddIdentityCore<ApplicationUser>()
		//	.AddRoles<IdentityRole>()
		//	.AddEntityFrameworkStores<ApplicationDbContext>()
		//	.AddSignInManager()
		//	.AddDefaultTokenProviders()
		//	.AddApiEndpoints();

		builder.Services.AddSingleton(TimeProvider.System);
        //builder.Services.AddTransient<IIdentityService, IdentityService>();
	}
}