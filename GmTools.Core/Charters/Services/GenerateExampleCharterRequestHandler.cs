using GmTools.Application.Common.Interfaces;
using GmTools.Core.Charters.Common;
using GmTools.Core.Charters.Models;
using GmTools.Data.Entities;
using GmTools.Data.Enums;
using GmTools.Repository.Charters.Queries;
using GmTools.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace GmTools.Core.Charters.Services;

public record GenerateExampleCharterHandlerRequest(AppUser AppUser) : IRequest;

public class GenerateExampleCharterRequestHandler : IRequestHandler<GenerateExampleCharterHandlerRequest>
{
	private const string defaultName = "New Horizon Expedition";

	private const string patronTypeName = "Expansion";
	private const string initialFocusName = "Research";
	private const int startingResourceUnits = 14;
	private const int daysPerCharterTurn = 7;

	private readonly IApplicationDbContext db;

	public GenerateExampleCharterRequestHandler(IApplicationDbContext db)
	{
		this.db = db;
	}

	public async Task Handle(GenerateExampleCharterHandlerRequest request, CancellationToken cancellationToken)
	{
		var catalog = await LoadCatalogAsync(cancellationToken);

		var charter = new Charter(
			defaultName,
			"An Expansion-backed colony surveying a temperate world, built around a river valley landing site.",
			request.AppUser,
			catalog.PatronType,
			catalog.InitialFocus)
		{
			ResourceUnits = startingResourceUnits
		};

		AddTraitChoice(charter, TraitChoiceStep.PatronFree, CharterTrait.Culture);
		AddTraitChoice(charter, TraitChoiceStep.FinalizeTraits, CharterTrait.Culture);
		AddTraitChoice(charter, TraitChoiceStep.FinalizeTraits, CharterTrait.Economy);

		var landfallHex = AddHex(charter, 0, 0, catalog.TerrainTypes[Constants.Terrains.Plains]);
		var forestHex = AddHex(charter, 0, 1, catalog.TerrainTypes[Constants.Terrains.Forest]);
		var mountainHex = AddHex(charter, -1, 0, catalog.TerrainTypes[Constants.Terrains.Mountain]);
		AddHex(charter, 1, -1, catalog.TerrainTypes[Constants.Terrains.Aquatic]);
		AddHex(charter, 1, 0, catalog.TerrainTypes[Constants.Terrains.Plains]);
		var roadHex = AddHex(charter, 2, 0, catalog.TerrainTypes[Constants.Terrains.Plains]);
		AddHex(charter, 3, 0, catalog.TerrainTypes[Constants.Terrains.Hill]);
		var ridgewatchHex = AddHex(charter, 4, 0, catalog.TerrainTypes[Constants.Terrains.Hill]);

		var landfall = AddSettlement(charter, landfallHex, "Landfall", isFirstSettlement: true);
		var ridgewatch = AddSettlement(charter, ridgewatchHex, "Ridgewatch", isFirstSettlement: false);

		EnsureCreationIsValid(charter);

		var builder = new ProjectTimeline(charter, catalog);

		var lumberNode = builder.OnHex("BuildResourceNode", forestHex, "Lumber camp in the river forest.");
		builder.OnHex("BuildResourceNode", mountainHex, "Open-pit iron mine.");

		builder.InSettlement("ResidentialImprovements", landfall);
		builder.InSettlement("GovernmentSeat", landfall, "The colony council meets here.");
		builder.InSettlement("School", landfall);
		builder.InSettlement("Library", landfall);
		builder.InSettlement("ReligiousInstitution", ridgewatch, "A shrine to Weydan on the ridge.");
		builder.InSettlement("ShoppingCenter", ridgewatch);
		builder.InSettlement("RechargingStation", ridgewatch);
		builder.ForCharter("WasteDisposal");
		builder.ForCharter("LawEnforcementAgency", "Colonial marshals patrol both settlements.");
		builder.InSettlement("RestaurantQuarter", landfall);
		builder.InSettlement("EntertainmentQuarter", ridgewatch);
		builder.InSettlement("Library", ridgewatch);
		builder.OnHex("Road", roadHex, "Connects Landfall and Ridgewatch.");
		builder.UpgradeOf("UpgradedResourceNode", lumberNode, "Automated sawmill.");

		db.Charters.Add(charter);
		await db.SaveChangesAsync(cancellationToken);
	}

	private async Task<ExampleCatalog> LoadCatalogAsync(CancellationToken cancellationToken)
	{
		var patronType = await db.PatronTypeDefinitions
			.SingleOrDefaultAsync(p => p.Name == patronTypeName, cancellationToken);
		var initialFocus = await db.InitialFocusDefinitions
			.SingleOrDefaultAsync(f => f.Name == initialFocusName, cancellationToken);
		var projects = await db.ProjectDefinitions
			.IncludePlacementRules()
			.ToDictionaryAsync(p => p.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);
		var terrainTypes = await db.TerrainTypes
			.ToDictionaryAsync(p => p.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);

		if (patronType is null || initialFocus is null || projects.Count == 0)
		{
			throw new InvalidOperationException(
				"The charter rules catalog is not seeded. Call CharterRulesSeeder.SeedAsync before creating the example charter.");
		}

		return new ExampleCatalog(patronType, initialFocus, projects, terrainTypes);
	}

	private static void AddTraitChoice(Charter charter, TraitChoiceStep step, CharterTrait trait)
	{
		charter.TraitChoices.Add(new CharterTraitChoice { Charter = charter, Step = step, Trait = trait });
	}

	private static CharterHex AddHex(Charter charter, int q, int r, TerrainType terrain)
	{
		var hex = new CharterHex { Charter = charter, Q = q, R = r, Terrain = terrain };
		charter.Hexes.Add(hex);
		return hex;
	}

	private static Settlement AddSettlement(Charter charter, CharterHex hex, string name, bool isFirstSettlement)
	{
		var settlement = new Settlement
		{
			Charter = charter,
			Hex = hex,
			Name = name,
			IsFirstSettlement = isFirstSettlement
		};
		hex.Settlement = settlement;
		charter.Settlements.Add(settlement);
		return settlement;
	}

	private static void EnsureCreationIsValid(Charter charter)
	{
		CharterCreationValidator charterCreationValidator = new(charter);
		
		var errors = charterCreationValidator.GetErrors();

		if (errors.Count > 0)
		{
			throw new InvalidOperationException(
				"The example charter breaks the creation rules: " + string.Join(" ", errors));
		}
	}

	private sealed record ExampleCatalog(
		PatronTypeDefinition PatronType,
		InitialFocusDefinition InitialFocus,
		IReadOnlyDictionary<string, ProjectDefinition> Projects,
		IReadOnlyDictionary<string, TerrainType> TerrainTypes)
	{
		public ProjectDefinition Project(string name) =>
			Projects.TryGetValue(name, out var definition)
				? definition
				: throw new InvalidOperationException(
					$"Project '{name}' is not in the catalog. Re-run CharterRulesSeeder.SeedAsync.");
	}

	private sealed class ProjectTimeline(Charter charter, ExampleCatalog catalog)
	{
		private readonly CharterProjectManager projectManager = new(charter);

		public CharterProject OnHex(string projectName, CharterHex hex, string? notes = null) =>
			projectManager.CreateProjectForHex(Checked(projectName), hex, notes);

		public CharterProject InSettlement(string projectName, Settlement settlement, string? notes = null) =>
			projectManager.CreateProjectForSettlement(Checked(projectName), settlement, notes);

		public CharterProject ForCharter(string projectName, string? notes = null) =>
			projectManager.CreateProjectForCharter(Checked(projectName), notes);

		public CharterProject UpgradeOf(string projectName, CharterProject target, string? notes = null) =>
			projectManager.CreateProjectForExistingProject(Checked(projectName), target, notes);

		private ProjectDefinition Checked(string projectName)
		{
			var definition = catalog.Project(projectName);
			var charterCalculator = new CharterCalculator(charter);
			var scores = charterCalculator.GetTraitScores();

			foreach (var requirement in definition.TraitRequirements)
			{
				int needed = projectManager.GetEffectiveRequirement(definition, requirement.Trait)!.Value;
				if (scores[requirement.Trait] < needed)
				{
					throw new InvalidOperationException(
						$"The example charter takes '{definition.Name}' with {requirement.Trait} " +
						$"{scores[requirement.Trait]}, but it needs {needed}.");
				}
			}

			return definition;
		}
	}
}
