using Kapsolah.Core.IService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Kapsolah.Api.Helpers
{
    public class CachedAttribute : Attribute, IAsyncActionFilter
    {
        private readonly int _timeToLive;

        public CachedAttribute(int timeToLive)
        {
            _timeToLive = timeToLive;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // can't inject obj from <IResponseCacheService> IMPLICITLY in the Ctor, 
            // so ask the CLR to create One EXPLICITLY 
            var responseCacheService = context.HttpContext.RequestServices.GetRequiredService<IResponseCacheService>();

            var cacheKey= GenerateCacheKeyFromRequest(context.HttpContext.Request);

            var response = await responseCacheService.GetCachedResponeAsync(cacheKey);


            if (!string.IsNullOrEmpty(response)) // if response cached
            {
                var result = new ContentResult()
                {
                    Content = response,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                context.Result = result;
                return;
            }

            // if response not cached
            var executionActionContext = await next.Invoke();
            
            if(executionActionContext.Result is OkObjectResult okObjectResult && okObjectResult is not null)
            {
                await responseCacheService.CacheResponeAsync(cacheKey, okObjectResult.Value, TimeSpan.FromSeconds(_timeToLive));
            }
        }

        private string GenerateCacheKeyFromRequest(HttpRequest request)
        {
            // {{url}}/Products?pageIndex=2&pageSize=5&sort=price
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(request.Path); // /Products

            // pageIndex=2
            // pageSize=5
            // sort=price
            foreach (var (key, value) in request.Query)
            {
                keyBuilder.Append($"|{key}-{value}");
            }
            return keyBuilder.ToString();
        }
    }
}
