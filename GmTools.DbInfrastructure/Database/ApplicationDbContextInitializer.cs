using GmTools.DbInfrastructure.Common.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace GmTools.DbInfrastructure.Database;

public static class InitialiserExtensions
{
	public static async Task InitialiseDatabaseAsync(this WebApplication app)
	{
		using var scope = app.Services.CreateScope();

		var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

		await initialiser.InitialiseAsync();
		await initialiser.SeedAsync();
	}
}

public class ApplicationDbContextInitialiser
{
	private readonly ILogger<ApplicationDbContextInitialiser> logger;
	private readonly ApplicationDbContext context;

	public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context)
	{
		this.logger = logger;
		this.context = context;
	}

	public async Task InitialiseAsync()
	{
		try
		{
			// See https://jasontaylor.dev/ef-core-database-initialisation-strategies
			await context.Database.EnsureDeletedAsync();
			await context.Database.EnsureCreatedAsync();
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred while initialising the database.");
			throw;
		}
	}

	public async Task SeedAsync()
	{
		try
		{
			await TrySeedAsync();
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "An error occurred while seeding the database.");
			throw;
		}
	}

	public async Task TrySeedAsync()
	{
		//TODO Normie 12/2/2026 - Uncomment if adding users
		//// Default roles
		//var administratorRole = new IdentityRole(Roles.Administrator);

		//if (_roleManager.Roles.All(r => r.Name != administratorRole.Name))
		//{
		//	await _roleManager.CreateAsync(administratorRole);
		//}

		//// Default users
		//var administrator = new ApplicationUser { UserName = "administrator@localhost", Email = "administrator@localhost" };

		//if (_userManager.Users.All(u => u.UserName != administrator.UserName))
		//{
		//	await _userManager.CreateAsync(administrator, "Administrator1!");
		//	if (!string.IsNullOrWhiteSpace(administratorRole.Name))
		//	{
		//		await _userManager.AddToRolesAsync(administrator, new[] { administratorRole.Name });
		//	}
		//}

		// Default data
		// Seed, if necessary
		var seeders = Assembly.GetExecutingAssembly()
			.GetExportedTypes()
				.Where(t => t is { IsAbstract: false, IsInterface: false }
						 && t.IsAssignableTo(typeof(ISeeder)));

		foreach (var type in seeders) {
			var task = (Task)type.GetMethod(nameof(ISeeder.TrySeedAsync))!.Invoke(type, [logger, context, CancellationToken.None ])!;
			await task;
		}
	}
}
