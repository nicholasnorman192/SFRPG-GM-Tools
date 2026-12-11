namespace GmTools.Application.Common.Interfaces;

public interface IUser
{
	public string? ID { get; }
	public ICollection<string>? Roles { get; }
}
