namespace GmTools.Data.Common;

public abstract class BaseAuditableEntity : BaseEntity
{
	public DateTimeOffset CreatedOn { get; set; }
	public string? CreatedBy { get; set; }

	public DateTimeOffset ModifiedOn { get; set; }
	public string? ModifiedBy { get; set; }
}
