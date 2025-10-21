using Kapsolah.Core.IService;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Kapsolah.Services
{
    public class ResponseCacheService : IResponseCacheService
    {
        private readonly IDatabase  _dataBase;

        public ResponseCacheService(IConnectionMultiplexer redis)
        {
            _dataBase = redis.GetDatabase();
        }

        public async Task CacheResponeAsync(string cacheKey, object response, TimeSpan timeToLive)
        {
            if (response == null) return;

            var serializationOptions = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var serializedResponse = JsonSerializer.Serialize(response, serializationOptions);

            await _dataBase.StringSetAsync(cacheKey, serializedResponse, timeToLive);
        }

        public async Task<string?> GetCachedResponeAsync(string cacheKey)
        {
            var cachedResponse = await _dataBase.StringGetAsync(cacheKey);

            if (cachedResponse.IsNullOrEmpty) return null;
            
            return cachedResponse;
        }
    }
}
