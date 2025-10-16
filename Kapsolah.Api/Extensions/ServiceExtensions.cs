
using Kapsolah.Api.Dtos.Helpers;
using Kapsolah.Api.Errors;
using Kapsolah.Core.IRepository;
using Kapsolah.Core.IService;
using Kapsolah.Core.Model.Identity;
using Kapsolah.Repository;
using Kapsolah.Repository.Identity;
using Kapsolah.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Kabsolah.Api.Extensions
{
    public static class ServiceExtensions 
    {
        public static IServiceCollection AddAppicationServices(this IServiceCollection services)
        {

            #region Register Services
            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));
            services.AddScoped(typeof(IUnitOfWork),typeof(UnitOfWork));
            services.AddScoped<IOrderService, OrderService>();

            services.AddIdentity<AppUser, IdentityRole>()
               .AddEntityFrameworkStores<AppIdentityDbContext>();
            #endregion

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
