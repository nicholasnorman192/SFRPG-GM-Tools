using DmTools.Application.Common.Interfaces;
using DmTools.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DmTools.DbInfrastructure.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
	public DbSet<Alien> Aliens => Set<Alien>();
	//public DbSet<AdvancedProject> AdvancedProjects => Set<AdvancedProject>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	}
}

