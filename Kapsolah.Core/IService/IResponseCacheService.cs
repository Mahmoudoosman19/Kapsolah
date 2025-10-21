using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.IService
{
    public interface IResponseCacheService
    {
        Task CacheResponeAsync(string cacheKey, object response, TimeSpan timeToLive);
        Task<string?> GetCachedResponeAsync(string cacheKey);
    }
}
