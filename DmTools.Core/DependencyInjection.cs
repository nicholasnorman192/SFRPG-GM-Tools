using Ardalis.GuardClauses;
using DmTools.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DmTools.Core;

public static class DependencyInjection
{
	public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
	{
		var connectionString = builder.Configuration.GetConnectionString(Constants.Services.Database);
		Guard.Against.Null(connectionString, message: $"Connection string '{Constants.Services.Database}' not found.");

		//TODO
		//builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
		//{
		//	options.UseSqlite(connectionString);
		//	options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
		//});


		//builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

		//builder.Services.AddScoped<ApplicationDbContextInitialiser>();

		//builder.Services.AddAuthorizationBuilder();

		//builder.Services
		//	.AddEntityFrameworkStores<ApplicationDbContext>()
		//	.AddApiEndpoints();

		//builder.Services.AddSingleton(TimeProvider.System);
	}
}