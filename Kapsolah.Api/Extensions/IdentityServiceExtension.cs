using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Identity;
using Kapsolah.Repository.Identity;
using Kapsolah.Services;
using Microsoft.AspNetCore.Identity;

namespace Kapsolah.Api.Extensions
{
    public static class IdentityServiceExtension
    {
        public static IServiceCollection AddIdentityService (this IServiceCollection services)
        {
            services.AddScoped(typeof(IAuthService), typeof(AuthService));

            services.AddIdentity<AppUser, IdentityRole>()
               .AddEntityFrameworkStores<AppIdentityDbContext>();

            return services;
        }
    }
}
