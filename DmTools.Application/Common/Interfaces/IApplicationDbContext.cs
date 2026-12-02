using DmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DmTools.Application.Common.Interfaces
{
	public interface IApplicationDbContext
	{
		DbSet<Alien> Aliens { get; }
	}
}