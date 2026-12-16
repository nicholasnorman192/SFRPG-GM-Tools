using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class TraitModifier : BaseAuditableEntity
{
	public CharterTrait Trait { get; set; }
	public int Amount { get; set; }
}
