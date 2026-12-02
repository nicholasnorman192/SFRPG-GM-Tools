using DmTools.DbInfrastructure.Database;
using Microsoft.Extensions.Logging;

namespace DmTools.DbInfrastructure.Common.Interfaces;

public interface ISeeder
{
	Task TrySeedAsync(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, CancellationToken cancellationToken = default);
}
