using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Application.Common.Interfaces;

public interface IApplicationDbContext
{
	DbSet<Alien> Aliens { get; }
	DbSet<TerrainType> TerrainTypes { get; }
	DbSet<PatronTypeDefinition> PatronTypeDefinitions { get; }
	DbSet<InitialFocusDefinition> InitialFocusDefinitions { get; }
	DbSet<ProjectDefinition> ProjectDefinitions { get; }
	DbSet<ProjectPrerequisite> ProjectPrerequisites { get; }
	DbSet<ProjectTerrainRestriction> ProjectTerrainRestrictions { get; }
	DbSet<Charter> Charters { get; }
	DbSet<CharterTraitChoice> CharterTraitChoices { get; }
	DbSet<CharterHex> CharterHexes { get; }
	DbSet<Settlement> Settlements { get; }
	DbSet<CharterProject> CharterProjects { get; }

	Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}