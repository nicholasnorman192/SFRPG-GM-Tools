using GmTools.Application.Common.Interfaces;
using GmTools.Data.Entities;
using GmTools.Repository.Charters.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Repository.Charters.Queries;

public class GetCharterQueries(IApplicationDbContext applicationDbContext) : IGetCharterQueries
{
	private readonly IApplicationDbContext dbContext = applicationDbContext;

	public IQueryable<Charter> GetChartersForUser(string userId)
	{
		return dbContext.Charters
			.AsNoTracking()
			.IncludeScoringGraph()
			.Where(x => x.OwnerID == userId);
	}
}
