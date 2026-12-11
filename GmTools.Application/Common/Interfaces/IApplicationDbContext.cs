using GmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GmTools.Application.Common.Interfaces;

public interface IApplicationDbContext
{
	DbSet<Alien> Aliens { get; }

	Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}