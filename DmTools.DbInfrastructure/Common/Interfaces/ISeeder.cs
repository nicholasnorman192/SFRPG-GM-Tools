using DmTools.DbInfrastructure.Database;
using Microsoft.Extensions.Logging;

namespace DmTools.DbInfrastructure.Common.Interfaces;

public interface ISeeder
{
	static abstract Task TrySeedAsync(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, CancellationToken cancellationToken = default);
}
