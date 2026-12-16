using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class ProjectDefinition : BaseAuditableEntity
{
	public long? TargetProjectDefinitionID { get; set; }

	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public int ResourceUnitCost { get; set; }
	public int CostPerExistingSettlement { get; set; }
	public int? MaxPerCharter { get; set; }
	public bool CreatesProjectInstance { get; set; } = true;
	public bool OccupiesHexExclusively { get; set; }
	public bool RequiresPartnerName { get; set; }
	public DieType? ProvidedResourceDie { get; set; }
	public int RequirementIncreasePerExistingInstance { get; set; }
	public int SettlementDieStepIncrease { get; set; }
	public string? SpecialBenefit { get; set; }
	public string? SpecialRules { get; set; }
	public string Source { get; set; } = string.Empty;
	public ProjectCategory Category { get; set; }
	public ProjectPlacement Placement { get; set; }

	public ProjectDefinition? TargetProjectDefinition { get; set; }

	public HashSet<TraitRequirement> TraitRequirements { get; } = [];
	public HashSet<TraitModifier> TraitBenefits { get; } = [];
	public HashSet<ProjectPrerequisite> Prerequisites { get; } = [];
	public HashSet<ProjectTerrainRestriction> AllowedTerrains { get; } = [];
}
