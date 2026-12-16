using GmTools.Data.Common;

namespace GmTools.Data.Entities;

public class ProjectTerrainRestriction
{
	public long ProjectDefinitionID { get; set; }
	public long TerrainID { get; set; }

	public ProjectDefinition ProjectDefinition { get; set; } = null!;
	public TerrainType Terrain { get; set; } = null!;
}
