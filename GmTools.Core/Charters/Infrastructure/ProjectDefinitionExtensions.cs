using GmTools.Data.Entities;

namespace GmTools.Core.Charters.Infrastructure;

public static class ProjectDefinitionExtensions
{
	public static bool AllowsTerrain(this ProjectDefinition projectDefinition, TerrainType terrain) =>
		projectDefinition.AllowedTerrains.Count == 0 
		|| projectDefinition.AllowedTerrains.Any(t => string.Equals(t.Terrain.Name, terrain.Name, StringComparison.OrdinalIgnoreCase));

	public static int GetCost(this ProjectDefinition projectDefinition, int existingSettlementCount) =>
		projectDefinition.ResourceUnitCost + projectDefinition.CostPerExistingSettlement * existingSettlementCount;
}
