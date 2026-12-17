using GmTools.Core.Charters.Infrastructure;
using GmTools.Data.Entities;
using GmTools.Data.Enums;

namespace GmTools.Core.Charters.Common;

public class CharterProjectManager
{
	private readonly Charter charter;

	public CharterProjectManager(Charter charter)
	{
		ArgumentNullException.ThrowIfNull(charter);
		this.charter = charter;
	}

	public CharterProject CreateProjectForHex(ProjectDefinition definition, CharterHex hex, string? notes = null)
	{
		ArgumentNullException.ThrowIfNull(hex);

		ValidateDefinition(definition, ProjectPlacement.Hex, withPartner: false);

		if (hex.Settlement is not null)
		{
			throw new InvalidOperationException(
				$"'{definition.Name}' is a hex project and cannot be placed on a hex that contains a settlement.");
		}

		if (!definition.AllowsTerrain(hex.Terrain))
		{
			string allowed = string.Join(
				", ", 
				definition
					.AllowedTerrains
					.Select(t => t.Terrain.Name));
			
			throw new InvalidOperationException(
				$"'{definition.Name}' requires {allowed} terrain but the hex is {hex.Terrain}.");
		}

		var project = BuildProject(definition, partnerName: null, notes);
		project.Hex = hex;
		project.HexID = hex.ID != 0 ? hex.ID : null;

		return project;
	}

	public CharterProject CreateProjectForSettlement(
		ProjectDefinition definition,
		Settlement settlement,
		string? notes = null)
	{
		ArgumentNullException.ThrowIfNull(settlement);

		ValidateDefinition(definition, ProjectPlacement.Settlement, withPartner: false);

		return PlaceInSettlement(BuildProject(definition, partnerName: null, notes), settlement);
	}

	public CharterProject CreateProjectForCharter( 
		ProjectDefinition definition,
		string? notes = null)
	{
		ValidateDefinition(definition, ProjectPlacement.Charter, withPartner: false);
		return BuildProject(definition, partnerName: null, notes);
	}

	public CharterProject CreateProjectForExistingProject(
		ProjectDefinition definition, 
		CharterProject target,
		string? notes = null)
	{
		ArgumentNullException.ThrowIfNull(target);
		ValidateDefinition(definition, ProjectPlacement.ExistingProject, withPartner: false);
		
		if (definition.TargetProjectDefinitionID is null || target.ProjectDefinitionID != definition.TargetProjectDefinitionID)
		{
			throw new ArgumentException(
				$"'{definition.Name}' cannot be applied to a project of definition {target.ProjectDefinitionID}.", nameof(target));
		}

		var project = BuildProject(definition, partnerName: null, notes);
		project.TargetCharterProject = target;
		project.TargetCharterProjectID = target.ID != 0 ? target.ID : null;

		return project;
	}

	public int? GetEffectiveRequirement(ProjectDefinition definition, CharterTrait trait)
	{
		ArgumentNullException.ThrowIfNull(charter);
		ArgumentNullException.ThrowIfNull(definition);

		var requirement = definition.TraitRequirements.FirstOrDefault(r => r.Trait == trait);
		if (requirement is null) return null;

		int existing = charter.Projects.Count(p => IsInstanceOf(p, definition));
		return requirement.MinimumScore + definition.RequirementIncreasePerExistingInstance * existing;
	}

	private CharterProject BuildProject(ProjectDefinition definition, string? partnerName, string? notes)
	{
		var project = new CharterProject
		{
			Charter = charter,
			CharterID = charter.ID,
			ProjectDefinition = definition,
			ProjectDefinitionID = definition.ID,
			PartnerName = partnerName?.Trim(),
			Notes = notes,
			ResourceDie = definition.Placement == ProjectPlacement.Hex ? definition.ProvidedResourceDie : null,
		};

		charter.Projects.Add(project);
		return project;
	}

	private static bool IsInstanceOf(CharterProject project, ProjectDefinition definition) =>
		ReferenceEquals(project.ProjectDefinition, definition)
		|| (definition.ID != 0 && project.ProjectDefinitionID == definition.ID);

	private static CharterProject PlaceInSettlement(CharterProject project, Settlement settlement)
	{
		project.Settlement = settlement;
		project.SettlementID = settlement.ID != 0 ? settlement.ID : null;

		return project;
	}

	private static void ValidateDefinition(ProjectDefinition definition, ProjectPlacement expected, bool withPartner)
	{
		ArgumentNullException.ThrowIfNull(definition);

		if (!definition.CreatesProjectInstance)
		{
			throw new ArgumentException(
				$"'{definition.Name}' changes hexes or settlements directly and is not stored as a CharterProject.",
				nameof(definition));
		}

		if (definition.Placement != expected)
		{
			throw new ArgumentException(
				$"'{definition.Name}' has placement {definition.Placement} and cannot be created as a {expected} project.",
				nameof(definition));
		}

		if (definition.RequiresPartnerName && !withPartner)
		{
			throw new ArgumentException(
				$"'{definition.Name}' requires the name of a partner political entity.",
				nameof(definition));
		}

		if (!definition.RequiresPartnerName && withPartner)
		{
			throw new ArgumentException($"'{definition.Name}' does not take a partner name.", nameof(definition));
		}
	}
}
