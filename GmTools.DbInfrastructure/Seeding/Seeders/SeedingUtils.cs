using GmTools.Data.Entities;
using GmTools.DbInfrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

internal static class SeedingUtils
{
	private const string TraitProperty = "Trait";
	private const string resourcePrefix = "GmTools.Seeding.Data.";

	private static readonly JsonSerializerOptions defaultJsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
		Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
	};

	public static async Task<T> GetResourceAsync<T>(string fileName, JsonSerializerOptions jsonOptions = null!, CancellationToken cancellationToken = default) where T : class
	{
		jsonOptions ??= defaultJsonOptions;

		var resourceName = resourcePrefix + fileName;

		using var stream = typeof(SeedingUtils).Assembly.GetManifestResourceStream(resourceName)
			?? throw new InvalidOperationException($"Embedded seed file '{fileName}' was not found.");

		T file;
		try
		{
			file = await JsonSerializer.DeserializeAsync<T>(stream, jsonOptions, cancellationToken)
				?? throw new InvalidOperationException($"Seed file '{fileName}' is empty.");
		}
		catch (JsonException ex)
		{
			throw new InvalidOperationException($"Seed file '{fileName}' is invalid: {ex.Message}", ex);
		}

		return file;
	}

	public static void CopyScalars<T>(ApplicationDbContext dbContext, T target, T source) where T : class
	{
		foreach (var property in dbContext.Entry(target).Properties)
		{
			var metadata = property.Metadata;
			if (metadata.IsPrimaryKey() || metadata.IsForeignKey() || metadata.PropertyInfo is null)
			{
				continue;
			}

			property.CurrentValue = metadata.PropertyInfo.GetValue(source);
		}
	}

	public static void SyncModifiers(List<TraitModifier> existing, IEnumerable<TraitModifier> desired)
	{
		var wanted = desired.ToDictionary(m => m.Trait, m => m.Amount);

		existing.RemoveAll(m => !wanted.ContainsKey(m.Trait));
		foreach (var modifier in existing)
		{
			modifier.Amount = wanted[modifier.Trait];
		}

		foreach (var (trait, amount) in wanted.Where(w => existing.All(m => m.Trait != w.Key)))
		{
			existing.Add(new TraitModifier { Trait = trait, Amount = amount });
		}
	}

	public static void SyncRequirements(List<TraitRequirement> existing, IEnumerable<TraitRequirement> desired)
	{
		var wanted = desired.ToDictionary(r => r.Trait, r => r.MinimumScore);

		existing.RemoveAll(r => !wanted.ContainsKey(r.Trait));
		foreach (var requirement in existing)
		{
			requirement.MinimumScore = wanted[requirement.Trait];
		}

		foreach (var (trait, minimum) in wanted.Where(w => existing.All(r => r.Trait != w.Key)))
		{
			existing.Add(new TraitRequirement { Trait = trait, MinimumScore = minimum });
		}
	}

	public static void SyncTerrains(List<ProjectTerrainRestriction> existing, IEnumerable<ProjectTerrainRestriction> desired, List<TerrainType> sourceTerrainTypes)
	{
		var wanted = desired.Select(t => t.Terrain.Name).ToHashSet();

		foreach (var terrain in wanted)
		{
			existing.Add(new ProjectTerrainRestriction
			{
				Terrain = sourceTerrainTypes.First(x => string.Equals(x.Name, terrain, StringComparison.OrdinalIgnoreCase))
			});
		}
	}

	public static void MapTraitModifiers<TOwner>(
		this OwnedNavigationBuilder<TOwner, TraitModifier> builder, string tableName, string ownerKeyColumn)
		where TOwner : class =>
		MapTraitItems(builder, tableName, ownerKeyColumn);

	public static void MapTraitRequirements<TOwner>(
		this OwnedNavigationBuilder<TOwner, TraitRequirement> builder, string tableName, string ownerKeyColumn)
		where TOwner : class =>
		MapTraitItems(builder, tableName, ownerKeyColumn);

	private static void MapTraitItems<TOwner, TItem>(
		OwnedNavigationBuilder<TOwner, TItem> builder, string tableName, string ownerKeyColumn)
		where TOwner : class
		where TItem : class
	{
		builder.ToTable(tableName);
		builder.WithOwner().HasForeignKey(ownerKeyColumn);
		builder.Property<long>("ID");
		builder.HasKey("ID");

		builder.HasIndex(ownerKeyColumn, "Trait").IsUnique();
	}
}