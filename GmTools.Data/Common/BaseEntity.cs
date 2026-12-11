using MediatR;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace GmTools.Data.Common;

public abstract class BaseEntity<T> where T : struct, IBinaryNumber<T>
{
	private readonly List<INotification> domainEvents = [];

	public T ID { get; set; }

	[NotMapped]
	public IReadOnlyCollection<INotification> DomainEvents => domainEvents.AsReadOnly();

	public void AddDomainEvent(INotification domainEvent)
	{
		domainEvents.Add(domainEvent);
	}

	public void RemoveDomainEvent(INotification domainEvent)
	{
		domainEvents.Remove(domainEvent);
	}

	public void ClearDomainEvents()
	{
		domainEvents.Clear();
	}
}

public abstract class BaseEntity : BaseEntity<long> { }