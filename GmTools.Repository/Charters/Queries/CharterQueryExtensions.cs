using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Repository.Charters.Queries;

public static class CharterQueryExtensions
{
	public static IQueryable<Charter> IncludeScoringGraph(this IQueryable<Charter> query)
	{
		return query
			.Include(c => c.PatronType)
			.Include(c => c.InitialFocus)
			.Include(c => c.TraitChoices)
			.Include(c => c.Hexes)
				.ThenInclude(x => x.Terrain)
			.Include(c => c.Settlements)
				.ThenInclude(s => s.Projects)
					.ThenInclude(p => p.ProjectDefinition)
			.Include(c => c.Projects)
				.ThenInclude(p => p.ProjectDefinition)
			.AsSplitQuery();
	}

	public static IQueryable<ProjectDefinition> IncludePlacementRules(this IQueryable<ProjectDefinition> query)
	{
		return query
			.Include(p => p.AllowedTerrains)
				.ThenInclude(r => r.Terrain)
			.Include(p => p.Prerequisites);
	}

	public static IQueryable<CharterHex> IncludePlacementRules(this IQueryable<CharterHex> query)
	{
		return query
			.Include(h => h.Settlement)
			.Include(h => h.Terrain)
			.Include(h => h.Projects);
	}
}
