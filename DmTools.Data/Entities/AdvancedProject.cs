using DmTools.Data.Common;

namespace DmTools.Data.Entities;

public class AdvancedProject : BaseAuditableEntity
{
	public required string Name { get; set; }

	public int? AccordRequirement { get; set; }
	public int? CultureRequirement { get; set; }
	public int? EconomyRequirement { get; set; }
	public int? MagicRequirement { get; set; }
	public int? TechnologyRequirement { get; set; }

	public int? AccordBonus { get; set; }
	public int? CultureBonus { get; set; }
	public int? EconomyBonus { get; set; }
	public int? MagicBonus { get; set; }
	public int? TechnologyBonus { get; set; }

	public string? MiscRequirements { get; set; }
	public int? Cost { get; set; }
	public required string Benefit { get; set; }
	public string? Description { get; set; }
	public string? BonusBenefit { get; set; }
}
