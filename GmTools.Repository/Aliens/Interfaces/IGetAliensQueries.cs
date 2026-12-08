using GmTools.Data.Entities;

namespace GmTools.Repository.Aliens.Interfaces
{
	public interface IGetAliensQueries
	{
		IQueryable<Alien> GetAliens(string? name, int[]? crs, string? type, string? environment, int offset, int limit);
	}
}