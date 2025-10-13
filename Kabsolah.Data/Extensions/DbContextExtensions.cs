using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Kabsolah.Data.Context;

namespace Kabsolah.Data.Extensions
{
    public static class DbContextExtensions
    {
        public static IServiceCollection AddAppDbContext(this IServiceCollection services, string connectionString)
        {
            
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString,
                    b => b.MigrationsAssembly("Kabsolah.Data"))); // مهم لو الـMigrations في مشروع منفصل

            return services;
        }
    }
}