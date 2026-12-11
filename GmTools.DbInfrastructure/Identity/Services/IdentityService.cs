using GmTools.Application.Common.Interfaces;
using GmTools.Application.Common.Models;
using GmTools.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GmTools.DbInfrastructure.Identity.Services;

public class IdentityService(
	UserManager<AppUser> userManager,
	IUserClaimsPrincipalFactory<AppUser> userClaimsPrincipalFactory,
	IAuthorizationService authorizationService) : IIdentityService
{
	private readonly UserManager<AppUser> userManager = userManager;
	private readonly IUserClaimsPrincipalFactory<AppUser> userClaimsPrincipalFactory = userClaimsPrincipalFactory;
	private readonly IAuthorizationService authorizationService = authorizationService;

	public async Task<string?> GetUserNameAsync(string userId)
	{
		var user = await userManager.FindByIdAsync(userId);

		return user?.UserName;
	}

	public async Task<(Result, string)> CreateUserAsync(string userName, string password)
	{
		var user = new AppUser
		{
			UserName = userName,
			Email = userName,
		};

		var result = await userManager.CreateAsync(user, password);

		return (result.ToApplicationResult(), user.Id);
	}

	public async Task<bool> IsInRoleAsync(string userId, string role)
	{
		var user = await userManager.FindByIdAsync(userId);

		return user != null && await userManager.IsInRoleAsync(user, role);
	}

	public async Task<bool> AuthorizeAsync(string userId, string policyName)
	{
		var user = await userManager.FindByIdAsync(userId);

		if (user == null)
		{
			return false;
		}

		var principal = await userClaimsPrincipalFactory.CreateAsync(user);

		var result = await authorizationService.AuthorizeAsync(principal, policyName);

		return result.Succeeded;
	}

	public async Task<Result> DeleteUserAsync(string userId)
	{
		var user = await userManager.FindByIdAsync(userId);

		return user != null ? await DeleteUserAsync(user) : Result.Success();
	}

	public async Task<Result> DeleteUserAsync(AppUser user)
	{
		var result = await userManager.DeleteAsync(user);

		return result.ToApplicationResult();
	}
}
