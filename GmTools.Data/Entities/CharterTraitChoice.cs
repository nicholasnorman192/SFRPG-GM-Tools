using GmTools.Data.Common;
using GmTools.Data.Enums;

namespace GmTools.Data.Entities;

public class CharterTraitChoice : BaseAuditableEntity
{
	public long CharterID { get; set; }

	public TraitChoiceStep Step { get; set; }
	public CharterTrait Trait { get; set; }

	public Charter Charter { get; set; } = null!;
}
