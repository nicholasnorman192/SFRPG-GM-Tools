using GmTools.Application.Common.Interfaces;
using System.Security.Claims;

namespace GmTools.Api.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : IUser
{
	private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

	public string? ID => httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
	public ICollection<string>? Roles => httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList();
}
