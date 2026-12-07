using DmTools.Core.Aliens.Models;

namespace DmTools.Core.Aliens.Interfaces
{
	public interface IGetAliensServices
	{
		Task<List<AlienDto>> GetAliensAsync(string? name, string? cr, string? type, string? environment, int offset, int limit);
	}
}