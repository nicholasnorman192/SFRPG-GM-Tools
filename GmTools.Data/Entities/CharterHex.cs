using GmTools.Data.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace GmTools.Data.Entities;

public class CharterHex : BaseAuditableEntity
{
	public long CharterID { get; init; }
	public long TerrainID { get; init; }
	public long? SettlementID { get; init; } = null;

	/// <summary>Axial column.</summary>
	public int Q { get; set; }

	/// <summary>Axial row.</summary>
	public int R { get; set; }

	public Charter Charter { get; set; } = null!;
	public TerrainType Terrain { get; set; } = null!;

	public Settlement? Settlement { get; set; }

	public HashSet<CharterProject> Projects { get; set; } = [];
}
