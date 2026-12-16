using GmTools.Data.Common;

namespace GmTools.Data.Entities;

public class InitialFocusDefinition : BaseAuditableEntity
{
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;

	public HashSet<TraitModifier> Adjustments { get; } = [];
}
