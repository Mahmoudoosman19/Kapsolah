using Kapsolah.Core.Model.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Repository.Identity
{
    public static class IdentityDataSeed
    {
        public static async Task SeedAsync(UserManager<AppUser> _userManager)
        {

            if (_userManager.Users.Count() == 0)
            {
                var user = new AppUser()
                {
                    DisplayName = "Mahmoud Osman",
                    Email = "Mahmoud4501@gmail.com",
                    UserName = "MahmoudOsman",
                    PhoneNumber = "01026971073"
                };

                await _userManager.CreateAsync(user, "Pa$$w0rd");
            }
        }
    }
}
