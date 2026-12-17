using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class CharterProject : BaseAuditableEntity
{
	public long CharterID { get; set; }
	public long ProjectDefinitionID { get; set; }

	public long? HexID { get; set; }
	public long? TargetCharterProjectID { get; set; }
	public long? SettlementID { get; set; }

	public DieType? ResourceDie { get; set; }
	public string? PartnerName { get; set; }
	public string? Notes { get; set; }

	public Charter Charter { get; set; } = null!;
	public ProjectDefinition ProjectDefinition { get; set; } = null!;

	public CharterHex? Hex { get; set; }
	public CharterProject? TargetCharterProject { get; set; }
	public Settlement? Settlement { get; set; }
}
