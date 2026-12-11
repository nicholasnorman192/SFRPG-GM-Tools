using Ardalis.GuardClauses;
using GmTools.Application.Common.Interfaces;
using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Database;
using GmTools.DbInfrastructure.Database.Interceptors;
using GmTools.DbInfrastructure.Identity.Services;
using GmTools.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GmTools.DbInfrastructure;

public static class DependencyInjection
{
	public static void AddDbInfrastructureServices(this IHostApplicationBuilder builder)
	{
		var connectionString = builder.Configuration.GetConnectionString(Constants.Services.Database);
		Guard.Against.Null(connectionString, message: $"Connection string '{Constants.Services.Database}' not found.");

		builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
		builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

		builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
		{
			options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
			options.UseSqlite(connectionString);
			options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
		});

		builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

		builder.Services.AddScoped<ApplicationDbContextInitializer>();

		builder.Services.AddAuthentication(options =>
			{
				options.DefaultScheme = IdentityConstants.ApplicationScheme;
				options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
			})
			.AddIdentityCookies();

		builder.Services.AddAuthorizationBuilder();

		builder.Services
			.AddIdentityCore<AppUser>()
			.AddRoles<IdentityRole>()
			.AddEntityFrameworkStores<ApplicationDbContext>()
			.AddSignInManager()
			.AddDefaultTokenProviders()
			.AddApiEndpoints();

		builder.Services.AddSingleton(TimeProvider.System);
		builder.Services.AddTransient<IIdentityService, IdentityService>();
	}
}