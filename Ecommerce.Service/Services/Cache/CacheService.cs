using Ecommerce.Core.Services.Contruct;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Ecommerce.Service.Services.Cache
{
    public class CacheService : ICache
    {
        private readonly IDatabase _database;
        public CacheService(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<string> GetCacheByKey(string key)
        {
            if (String.IsNullOrEmpty(key)) return "badRequest the key oF Cahce doesn't exist";
            var cache = await _database.StringGetAsync(key);
            return cache.ToString();

        }

        public async Task SetCache(string key, object response, TimeSpan expiretime)
        {
            await _database.StringSetAsync(
                key, JsonSerializer.Serialize(response), expiretime);
       
        }
    }
}
