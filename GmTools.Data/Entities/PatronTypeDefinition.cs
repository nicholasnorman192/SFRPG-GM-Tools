using GmTools.Data.Common;

namespace GmTools.Data.Entities;

public class PatronTypeDefinition : BaseAuditableEntity
{
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public int FreeTraitIncreases { get; set; } = 1;

	public HashSet<TraitModifier> Adjustments { get; set; } = [];
}
