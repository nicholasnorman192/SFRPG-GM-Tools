using Microsoft.AspNetCore.Identity;

namespace GmTools.Data.Entities;

public class AppUser : IdentityUser
{
	public HashSet<Charter> Charters = [];
}
