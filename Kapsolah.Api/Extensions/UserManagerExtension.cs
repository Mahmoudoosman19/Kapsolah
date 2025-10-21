using Kapsolah.Core.Model.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace Kapsolah.Api.Extensions
{
    public static class UserManagerExtension
    {
        public async static Task<AppUser> GetUserWithAddressAsync(this UserManager<AppUser> userManager,ClaimsPrincipal User)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var user = await userManager.Users.Include(U=>U.Address).SingleOrDefaultAsync(U=>U.Email == email);
            return user;
        }
    }
}
