using DmTools.Data.Entities;
using DmTools.DbInfrastructure.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace DmTools.DbInfrastructure.Database.Seeding.Seeders;

public record AlienSeedDto(string Name, string Cr, string Type, string Environment, string Link);

public class AlienSeeder : ISeeder
{
	async public Task TrySeedAsync(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, CancellationToken cancellationToken = default)
	{
		if (await context.Aliens.AnyAsync(cancellationToken))
		{
			logger.LogInformation("Aliens already seeded.");
			return;
		}

		var json = await File.ReadAllTextAsync("./Database/Seeding/Content/Aliens", cancellationToken);
		var rows = JsonSerializer.Deserialize<List<AlienSeedDto>>(
			json, 
			new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

		var aliens = rows
			.DistinctBy(x => x.Link)
			.Select(x =>
			{
				var (num, den) = ParseCr(x.Cr);
				return new Alien
				{
					Name = x.Name,
					Link = x.Link,
					Type = Clean(x.Type)?.ToLowerInvariant(),
					Environment = Clean(x.Environment),
					CrNumerator = num,
					CrDenominator = den,
				};
			});

		context.Aliens.AddRange(aliens);
		await context.SaveChangesAsync(cancellationToken);
	}

	private static string? Clean(string? s) =>
		string.IsNullOrWhiteSpace(s) || s is "—" or "&mdash;" ? null : s.Trim();

	private static (int? Num, int? Den) ParseCr(string? cr)
	{
		if (string.IsNullOrWhiteSpace(cr))
		{
			return (null, null);
		}

		var p = cr.Split('/');
		if (p.Length == 2 && int.TryParse(p[0], out var n) && int.TryParse(p[1], out var d) && d > 0)
		{
			return (n, d);
		}

		return int.TryParse(p[0], out var whole) ? (whole, 1) : (null, null);
	}
}
