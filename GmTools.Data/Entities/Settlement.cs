using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class Settlement : BaseAuditableEntity
{
	public long CharterID { get; init; }
	public long HexID { get; set; }

	public string Name { get; set; } = string.Empty;
	public bool IsFirstSettlement { get; set; }

	public DieType BaseSettlementDie { get; set; } = DieType.D6;
	public Charter Charter { get; set; } = null!;
	public CharterHex Hex { get; set; } = null!;

	public HashSet<CharterProject> Projects { get; } = [];
}
