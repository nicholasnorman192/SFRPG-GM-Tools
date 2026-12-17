using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Common.Interfaces;
using GmTools.DbInfrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

public class AlienSeeder : ISeeder
{
	private static readonly JsonSerializerOptions jsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
	};

	public static async Task<bool> AlreadySeeded(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, CancellationToken cancellationToken = default)
	{
		if (!await context.Aliens.AnyAsync(cancellationToken))
		{
			return false;
		}

		logger.LogInformation("Aliens already seeded.");
		return true;
	}

	public static async Task TrySeedAsync(ILogger<ApplicationDbContextInitializer> logger, ApplicationDbContext context, CancellationToken cancellationToken = default)
	{
		var rows = await SeedingUtils.GetResourceAsync<List<AlienSeedDto>>("aliens.json", jsonOptions, cancellationToken);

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
