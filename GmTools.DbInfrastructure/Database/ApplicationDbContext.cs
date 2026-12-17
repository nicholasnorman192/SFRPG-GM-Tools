using GmTools.Application.Common.Interfaces;
using GmTools.Data.Entities;
using GmTools.Data.Enums;
using GmTools.Shared;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GmTools.DbInfrastructure.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options), IApplicationDbContext
{
	private static readonly Type[] persistedEnums = [.. typeof(CharterTrait).Assembly
		.GetTypes()
		.Where(t => t.IsEnum && t.Namespace == typeof(CharterTrait).Namespace)];

	public DbSet<Alien> Aliens => Set<Alien>();
	
	public DbSet<TerrainType> TerrainTypes => Set<TerrainType>();

	public DbSet<PatronTypeDefinition> PatronTypeDefinitions => Set<PatronTypeDefinition>();
	public DbSet<InitialFocusDefinition> InitialFocusDefinitions => Set<InitialFocusDefinition>();
	public DbSet<ProjectDefinition> ProjectDefinitions => Set<ProjectDefinition>();
	public DbSet<ProjectPrerequisite> ProjectPrerequisites => Set<ProjectPrerequisite>();
	public DbSet<ProjectTerrainRestriction> ProjectTerrainRestrictions => Set<ProjectTerrainRestriction>();

	public DbSet<Charter> Charters => Set<Charter>();
	public DbSet<CharterTraitChoice> CharterTraitChoices => Set<CharterTraitChoice>();
	public DbSet<CharterHex> CharterHexes => Set<CharterHex>();
	public DbSet<Settlement> Settlements => Set<Settlement>();
	public DbSet<CharterProject> CharterProjects => Set<CharterProject>();

	protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
	{
		foreach (var enumType in persistedEnums)
		{
			configurationBuilder.Properties(enumType)
				.HaveConversion<string>()
				.HaveMaxLength(Constants.Database.Restrictions.PersistedEnumMaxLenght);
		}
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	}
}
