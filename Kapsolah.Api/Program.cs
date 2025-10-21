using Kabsolah.Api.Extensions;
using Kapsolah.Api.Dtos.Helpers;
using Kapsolah.Api.Errors;
using Kapsolah.Api.Extensions;
using Kapsolah.Api.Middlewares;
using Kapsolah.Core.IRepository;
using Kapsolah.Core.Model.Identity;
using Kapsolah.Repository;
using Kapsolah.Repository.Data;
using Kapsolah.Repository.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Threading.Tasks;



namespace Kapsolah.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            #region Configure Services

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            #region DbConnection String
            builder.Services.AddDbContext<KapsolahContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });
            // redis
            builder.Services.AddSingleton<IConnectionMultiplexer>((service) =>
            {
                var connection = builder.Configuration.GetConnectionString("redis");
                return ConnectionMultiplexer.Connect(connection);
            });
            //identity
            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("identity"))
            );
            #endregion

            builder.Services.AddIdentityService();
            builder.Services.AddAppicationServices(builder.Configuration); 
            #endregion


            var app = builder.Build();


            #region Configure Kestrel MiddleWares
            app.UseMiddleware<ExceptionMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseHttpsRedirection();

            app.UseStaticFiles();


            app.MapControllers(); 

            app.UseAuthentication();

            app.UseAuthorization();
            #endregion

            #region Updating Db and Seeding
            using var scope = app.Services.CreateScope();
            var service = scope.ServiceProvider;

            var context = service.GetRequiredService<KapsolahContext>();
            var identityContext = service.GetRequiredService<AppIdentityDbContext>();

            var loggerFactory = service.GetRequiredService<ILoggerFactory>();
            try
            {
                #region AppContext Migration & DataSeed
                await context.Database.MigrateAsync();
                await KapsolahDataSeed.SeedAsync(context); 
                #endregion

                #region Identity Migration & DataSeed
                await identityContext.Database.MigrateAsync();
                var userManager = service.GetRequiredService<UserManager<AppUser>>();
                await IdentityDataSeed.SeedAsync(userManager); 
                #endregion
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "An error occured while updating database!");
            }
            #endregion


            app.Run();
        }
    }
}
