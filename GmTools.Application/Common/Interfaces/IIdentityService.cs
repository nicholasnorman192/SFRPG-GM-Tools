using GmTools.Application.Common.Models;
using GmTools.Data.Entities;

namespace GmTools.Application.Common.Interfaces;

public interface IIdentityService
{
	Task<bool> AuthorizeAsync(string userId, string policyName);
	Task<(Result, string)> CreateUserAsync(string userName, string password);
	Task<Result> DeleteUserAsync(AppUser user);
	Task<Result> DeleteUserAsync(string userId);
	Task<string?> GetUserNameAsync(string userId);
	Task<bool> IsInRoleAsync(string userId, string role);
}