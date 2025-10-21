
using Kapsolah.Api.Dtos.Helpers;
using Kapsolah.Api.Errors;
using Kapsolah.Core.IRepository;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Identity;
using Kapsolah.Repository;
using Kapsolah.Repository.Identity;
using Kapsolah.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Kabsolah.Api.Extensions
{
    public static class ServiceExtensions 
    {
        public static IServiceCollection AddAppicationServices(this IServiceCollection services,IConfiguration configuration)
        {

            #region Register Services
            services.AddSingleton(typeof(IResponseCacheService),typeof(ResponseCacheService));
            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));
            services.AddScoped(typeof(IUnitOfWork),typeof(UnitOfWork));
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped(typeof(IProductService),typeof(ProductService));


            #endregion

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateAudience = true,
                        ValidAudience = configuration["JWT:ValidAudience"],
                        ValidateIssuer = true,
                        ValidIssuer = configuration["JWT:ValidIssuer"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"])),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromDays( double.Parse(configuration["JWT:DurationInDays"]))

                    };

                });
                

            services.AddAutoMapper(typeof(MappingProfiles));

            #region Error Handling
            services.Configure<ApiBehaviorOptions>(options =>
               {
                   options.InvalidModelStateResponseFactory = (actionContext) =>
                   {
                       var errors = actionContext.ModelState.Where(p => p.Value.Errors.Count() > 0)
                           .SelectMany(p => p.Value.Errors)
                           .Select(p => p.ErrorMessage)
                           .ToList();
                       var validationErrorResponse = new ApiValidationErrorResponse()
                       {
                           Errors = errors
                       };
                       return new BadRequestObjectResult(validationErrorResponse);
                   };
               }); 
            #endregion


            return services;
        }
    }
}
