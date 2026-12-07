
using DmTools.Application.Common.Interfaces;
using DmTools.Data.Entities;
using DmTools.Repository.Aliens.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DmTools.Repository.Aliens.Queries;

public class GetAliensQueries(IApplicationDbContext applicationDbContext) : IGetAliensQueries
{
	private readonly IApplicationDbContext applicationDbContext = applicationDbContext;

	public IQueryable<Alien> GetAliens(string? name, int[]? crs, string? type, string? environment, int offset, int limit)
	{
		IQueryable<Alien> query = applicationDbContext.Aliens.AsNoTracking();

		if (!string.IsNullOrWhiteSpace(name))
		{
			query = query.Where(x => EF.Functions.Like(x.Name, name));
		}

		if (crs is not null && crs.Length != 0)
		{
			query = query.Where(x => crs.Any(y => y == x.CrValue));
		}

		if (!string.IsNullOrWhiteSpace(type))
		{
			query = query.Where(x => EF.Functions.Like(x.Environment, environment));
		}

		return query.Skip(offset).Take(limit);
	}
}