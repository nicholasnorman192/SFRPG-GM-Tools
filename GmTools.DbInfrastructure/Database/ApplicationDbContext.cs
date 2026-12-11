using GmTools.Application.Common.Interfaces;
using GmTools.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GmTools.DbInfrastructure.Database;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options), IApplicationDbContext
{
	public DbSet<Alien> Aliens => Set<Alien>();
	//public DbSet<AdvancedProject> AdvancedProjects => Set<AdvancedProject>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	}
}

