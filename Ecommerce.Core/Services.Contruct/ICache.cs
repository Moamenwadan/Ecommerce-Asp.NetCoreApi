using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Core.Services.Contruct
{
    public interface ICache
    {
        Task<string> GetCacheByKey(string key);
        Task SetCache(string key,object response,TimeSpan expiretime);
    }
}
