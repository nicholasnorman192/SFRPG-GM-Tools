using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class TraitRequirement : BaseAuditableEntity
{
	public CharterTrait Trait { get; set; }
	public int MinimumScore { get; set; }
}
