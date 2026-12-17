using GmTools.Data.Entities;

namespace GmTools.Repository.Charters.Interfaces;

public interface IGetCharterQueries
{
	IQueryable<Charter> GetChartersForUser(string userId);
}