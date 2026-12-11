using System.Numerics;

namespace GmTools.Data.Common;

public abstract class BaseAuditableEntity<T> : BaseEntity<T> where T : struct, IBinaryNumber<T>
{
	public DateTimeOffset CreatedOn { get; set; }
	public string? CreatedBy { get; set; }

	public DateTimeOffset ModifiedOn { get; set; }
	public string? ModifiedBy { get; set; }
}

public abstract class BaseAuditableEntity : BaseAuditableEntity<long> { }