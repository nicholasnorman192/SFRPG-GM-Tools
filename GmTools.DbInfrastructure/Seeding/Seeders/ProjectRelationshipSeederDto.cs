using GmTools.Data.Enums;

namespace GmTools.DbInfrastructure.Seeding.Seeders;

internal sealed class PublicRelationshipSeederDto
{
	public List<PrerequisiteLink> Prerequisites { get; init; } = [];
	public List<UpgradeLink> Upgrades { get; init; } = [];

	internal sealed class PrerequisiteLink
	{
		public required string Project { get; init; }
		public required string Requires { get; init; }
		public required PrerequisiteScope Scope { get; init; }
		public long? AlternativeGroup { get; init; }
	}

	internal sealed class UpgradeLink
	{
		public required string Project { get; init; }
		public required string Target { get; init; }
	}
}
