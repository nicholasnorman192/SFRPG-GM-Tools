using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Common.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;
using GmTools.Shared;

namespace GmTools.DbInfrastructure.Database;

public static class InitializerExtensions
{
	public static async Task InitializeDatabaseAsync(this WebApplication app)
	{
		using var scope = app.Services.CreateScope();

		var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitializer>();

		await initialiser.InitializeAsync();
		await initialiser.SeedAsync();
	}
}

public class ApplicationDbContextInitializer
{
	private readonly ILogger<ApplicationDbContextInitializer> logger;
	private readonly ApplicationDbContext context;
	private readonly UserManager<AppUser> userManager;
	private readonly RoleManager<IdentityRole> roleManager;

	public ApplicationDbContextInitializer(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
	{
		this.logger = logger;
		this.context = context;
		this.userManager = userManager;
		this.roleManager = roleManager;
	}

	public async Task InitializeAsync()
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
		var administratorRole = new IdentityRole(Constants.Roles.Administrator);

		if (roleManager.Roles.All(r => r.Name != administratorRole.Name))
		{
			await roleManager.CreateAsync(administratorRole);
		}

		// Default users
		var administrator = new AppUser { UserName = "administrator@localhost", Email = "administrator@localhost" };

		if (userManager.Users.All(u => u.UserName != administrator.UserName))
		{
			await userManager.CreateAsync(administrator, "Administrator1!");
			if (!string.IsNullOrWhiteSpace(administratorRole.Name))
			{
				await userManager.AddToRolesAsync(administrator, new[] { administratorRole.Name });
			}
		}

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
