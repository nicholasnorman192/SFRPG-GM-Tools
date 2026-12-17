using GmTools.Data.Entities;
using GmTools.Data.Enums;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

internal sealed class ProjectSeedFileDto
{
	public required ProjectCategory Category { get; init; }
	public required string Source { get; init; }
	public List<ProjectData> Projects { get; init; } = [];

	private static readonly JsonSerializerOptions jsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true,
		UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
		Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
	};

	public static async Task<IReadOnlyList<ProjectDefinition>> LoadAsync(string fileName, CancellationToken cancellationToken = default)
	{
		ProjectSeedFileDto file = await SeedingUtils.GetResourceAsync<ProjectSeedFileDto>(fileName, jsonOptions, cancellationToken);

		return [.. file.Projects.Select(p => p.ToDefinition(file.Category, file.Source))];
	}

	internal sealed class ProjectData
	{
		public required string Name { get; init; }
		public required string Description { get; init; }
		public required ProjectPlacement Placement { get; init; }
		public required int ResourceUnitCost { get; init; }
		public int CostPerExistingSettlement { get; init; }
		public int? MaxPerCharter { get; init; }
		public bool CreatesProjectInstance { get; init; } = true;
		public bool OccupiesHexExclusively { get; init; }
		public bool RequiresPartnerName { get; init; }
		public DieType? ProvidedResourceDie { get; init; }
		public int RequirementIncreasePerExistingInstance { get; init; }
		public int SettlementDieStepIncrease { get; init; }
		public Dictionary<CharterTrait, int> TraitRequirements { get; init; } = [];
		public Dictionary<CharterTrait, int> TraitBenefits { get; init; } = [];
		public List<string> AllowedTerrains { get; init; } = [];
		public string? SpecialBenefit { get; init; }
		public string? SpecialRules { get; init; }

		public ProjectDefinition ToDefinition(ProjectCategory category, string source)
		{
			var project = new ProjectDefinition
			{
				Name = Name,
				Description = Description,
				Category = category,
				Source = source,
				Placement = Placement,
				ResourceUnitCost = ResourceUnitCost,
				CostPerExistingSettlement = CostPerExistingSettlement,
				MaxPerCharter = MaxPerCharter,
				CreatesProjectInstance = CreatesProjectInstance,
				OccupiesHexExclusively = OccupiesHexExclusively,
				RequiresPartnerName = RequiresPartnerName,
				ProvidedResourceDie = ProvidedResourceDie,
				RequirementIncreasePerExistingInstance = RequirementIncreasePerExistingInstance,
				SettlementDieStepIncrease = SettlementDieStepIncrease,
				SpecialBenefit = SpecialBenefit,
				SpecialRules = SpecialRules,
			};

			project.TraitRequirements.AddRange(
				TraitRequirements.Select(r => new TraitRequirement { Trait = r.Key, MinimumScore = r.Value }));
			project.TraitBenefits.AddRange(
				TraitBenefits.Select(b => new TraitModifier { Trait = b.Key, Amount = b.Value }));
			project.AllowedTerrains.AddRange(
				AllowedTerrains.Select(t => new ProjectTerrainRestriction { Terrain = new TerrainType() { Name = t } }));

			return project;
		}
	}
}
