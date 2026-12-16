using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class ProjectPrerequisite : BaseEntity
{
	public long ProjectDefinitionID { get; set; }
	public long RequiredProjectDefinitionID { get; set; }
	public long? AlternativeGroup { get; set; }

	public PrerequisiteScope Scope { get; set; } = PrerequisiteScope.Charter;

	public ProjectDefinition ProjectDefinition { get; set; } = null!;
	public ProjectDefinition RequiredProjectDefinition { get; set; } = null!;
}
