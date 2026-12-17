using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Common.Interfaces;
using GmTools.DbInfrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

public class ProjectSeeder : ISeeder
{
	public static async Task<bool> AlreadySeeded(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, CancellationToken cancellationToken = default)
	{
		if (!await context.ProjectDefinitions.AnyAsync(cancellationToken))
		{
			return false;
		}

		logger.LogInformation("Projects and their relationships already seeded.");
		return true;
	}

	public static async Task TrySeedAsync(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
	{
		var basicProjectsTask = ProjectSeedFileDto.LoadAsync("basic-projects.json", cancellationToken);
		var advancedProjectsTask = ProjectSeedFileDto.LoadAsync("advanced-projects.json", cancellationToken);
		var projectRelationshipsTask = SeedingUtils.GetResourceAsync<PublicRelationshipSeederDto>("project-relationships.json", cancellationToken: cancellationToken);
		var terrainTypesTask = SeedingUtils.GetResourceAsync<IReadOnlyList<string>>("terrains.json", cancellationToken: cancellationToken);

		await Task.WhenAll(basicProjectsTask, advancedProjectsTask, projectRelationshipsTask, terrainTypesTask);

		var basicProjects = await basicProjectsTask;
		var advancedProjects = await advancedProjectsTask;
		var projectRelationships = await projectRelationshipsTask;

		var terrainTypes = (await terrainTypesTask).Select(x => new TerrainType() { Name = x }).ToList();
		dbContext.TerrainTypes.AddRange(terrainTypes);

		var projects = basicProjects.Concat(advancedProjects).ToList();

		MapRelationships(projects, projectRelationships);

		ProjectValidator.ValidateProjects(projects);

		var persisted = (await dbContext.ProjectDefinitions
			.Include(p => p.Prerequisites).ThenInclude(p => p.RequiredProjectDefinition)
			.Include(p => p.AllowedTerrains)
			.ToListAsync(cancellationToken))
			.ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

		foreach (var project in projects)
		{
			var entity = new ProjectDefinition { Name = project.Name };
			dbContext.ProjectDefinitions.Add(entity);
			persisted[project.Name] = entity;

			SeedingUtils.CopyScalars(dbContext, entity, project);
			SeedingUtils.SyncRequirements(entity.TraitRequirements, project.TraitRequirements);
			SeedingUtils.SyncModifiers(entity.TraitBenefits, project.TraitBenefits);
			SeedingUtils.SyncTerrains(entity.AllowedTerrains, project.AllowedTerrains, terrainTypes);
		}

		await dbContext.SaveChangesAsync(cancellationToken);
	}

	private static void MapRelationships(List<ProjectDefinition> projects, PublicRelationshipSeederDto projectRelationships)
	{
		var projectsByName = new Dictionary<string, ProjectDefinition>(StringComparer.OrdinalIgnoreCase);

		foreach (var project in projects)
		{
			projectsByName.TryAdd(project.Name, project);
		}

		foreach (var link in projectRelationships.Prerequisites)
		{
			FindProject(projectsByName, link.Project).Prerequisites.Add(new ProjectPrerequisite
			{
				RequiredProjectDefinition = FindProject(projectsByName, link.Requires),
				Scope = link.Scope,
				AlternativeGroup = link.AlternativeGroup,
			});
		}

		foreach (var upgrade in projectRelationships.Upgrades)
		{
			FindProject(projectsByName, upgrade.Project).TargetProjectDefinition = FindProject(projectsByName, upgrade.Target);
		}
	}

	//private static void SyncPrerequisites(ProjectDefinition entity, ProjectDefinition wanted, Dictionary<string, ProjectDefinition> persisted)
	//{
	//	var desiredByName = wanted.Prerequisites.ToDictionary(
	//		p => p.RequiredProjectDefinition.Name, StringComparer.OrdinalIgnoreCase);

	//	entity.Prerequisites.RemoveAll(p =>
	//		p.RequiredProjectDefinition is null || !desiredByName.ContainsKey(p.RequiredProjectDefinition.Name));

	//	foreach (var current in entity.Prerequisites)
	//	{
	//		var source = desiredByName[current.RequiredProjectDefinition.Name];
	//		current.Scope = source.Scope;
	//		current.AlternativeGroup = source.AlternativeGroup;
	//	}

	//	foreach (var (requiredName, source) in desiredByName)
	//	{
	//		if (entity.Prerequisites.Any(x => string.Equals(x.RequiredProjectDefinition.Name, requiredName, StringComparison.OrdinalIgnoreCase)))
	//		{
	//			continue;
	//		}

	//		entity.Prerequisites.Add(new ProjectPrerequisite
	//		{
	//			RequiredProjectDefinition = persisted[requiredName],
	//			Scope = source.Scope,
	//			AlternativeGroup = source.AlternativeGroup
	//		});
	//	}
	//}

	private static ProjectDefinition FindProject(Dictionary<string, ProjectDefinition> byName, string name) =>
		byName.TryGetValue(name, out var project)
			? project
			: throw new InvalidOperationException($"Seed data references unknown project '{name}'.");
}