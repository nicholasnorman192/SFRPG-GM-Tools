using GmTools.Application.Common.Interfaces;
using GmTools.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GmTools.DbInfrastructure.Database.Interceptors;

public class AuditableEntityInterceptor(IUser user, TimeProvider dateTime) : SaveChangesInterceptor
{
	private readonly IUser user = user;
	private readonly TimeProvider timeProvider = dateTime;

	public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
	{
		UpdateEntities(eventData.Context);

		return base.SavingChanges(eventData, result);
	}

	public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
		DbContextEventData eventData, 
		InterceptionResult<int> result, 
		CancellationToken cancellationToken = default)
	{
		UpdateEntities(eventData.Context);

		return base.SavingChangesAsync(eventData, result, cancellationToken);
	}

	public void UpdateEntities(DbContext? context)
	{
		if (context == null)
		{
			return;
		}

		foreach (var entry in context.ChangeTracker.Entries<BaseAuditableEntity>()
			.Where(x => x.State is EntityState.Added or EntityState.Modified || x.HasChangedOwnedEntities()))
		{
			var utcNow = timeProvider.GetUtcNow();
			if (entry.State == EntityState.Added)
			{
				entry.Entity.CreatedBy = user.ID;
				entry.Entity.CreatedOn = utcNow;
			}
			entry.Entity.ModifiedBy = user.ID;
			entry.Entity.ModifiedOn = utcNow;
		}
	}
}

public static class Extensions
{
	public static bool HasChangedOwnedEntities(this EntityEntry entry) =>
		entry.References.Any(r => r.TargetEntry != null 
			&& r.TargetEntry.Metadata.IsOwned() 
			&& (r.TargetEntry.State == EntityState.Added || r.TargetEntry.State == EntityState.Modified));
}