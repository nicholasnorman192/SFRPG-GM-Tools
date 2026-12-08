using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Common.Interfaces;
using GmTools.DbInfrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

public class AlienSeeder : ISeeder
{
	static async public Task TrySeedAsync(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, CancellationToken cancellationToken = default)
	{
		if (await context.Aliens.AnyAsync(cancellationToken))
		{
			logger.LogInformation("Aliens already seeded.");
			return;
		}

		var asm = typeof(AlienSeeder).Assembly;
		var resource = asm.GetManifestResourceNames().Single(n => n.EndsWith("aliens.json"));

		await using (var stream = asm.GetManifestResourceStream(resource)!)
		{
			var rows = (await JsonSerializer.DeserializeAsync<List<AlienSeedDto>>(
				stream,
				new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
				cancellationToken))!;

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
		}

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
