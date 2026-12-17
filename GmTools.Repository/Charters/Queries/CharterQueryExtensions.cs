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
			.Include(c => c.Settlements)
				.ThenInclude(s => s.Projects)
					.ThenInclude(p => p.ProjectDefinition)
			.Include(c => c.Projects)
				.ThenInclude(p => p.ProjectDefinition)
			.AsSplitQuery();
	}
}
