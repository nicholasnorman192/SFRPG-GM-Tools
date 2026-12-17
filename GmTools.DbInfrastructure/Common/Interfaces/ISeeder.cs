using GmTools.DbInfrastructure.Database;
using Microsoft.Extensions.Logging;

namespace GmTools.DbInfrastructure.Common.Interfaces;

public interface ISeeder
{
	static abstract Task<bool> AlreadySeeded(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, CancellationToken cancellationToken = default);
	static abstract Task TrySeedAsync(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, CancellationToken cancellationToken = default);
}
