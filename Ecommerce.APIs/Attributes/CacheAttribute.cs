using Ecommerce.Core.Services.Contruct;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace Ecommerce.APIs.Attributes
{
    public class CacheAttribute : Attribute, IAsyncActionFilter
    {
        private int _ExpireTime;
        public CacheAttribute(int ExpireTime)
        {
            _ExpireTime = ExpireTime;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // 1 GetCacheService
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<ICache>();

            // 2 Generate Key for KeyRedis
            var request = context.HttpContext.Request;

            var CacheKey = context.HttpContext.Request.Path.ToString();
            foreach (var item in request.Query.OrderBy(X=>X.Key))
            {
                CacheKey += $"|{item.Key}={item.Value}"; 
            }
            // 3 Check if it exist in Cache 
            var DataInCache =await CacheService.GetCacheByKey(CacheKey);
            if (!string.IsNullOrWhiteSpace(DataInCache))
            {
                context.Result = new ContentResult() { StatusCode=200,ContentType="application/json" ,Content=DataInCache };
                return;
            }
            var executed = await next();
            if(executed.Result is  OkObjectResult reponse)
            {
            await CacheService.SetCache(CacheKey, reponse.Value, TimeSpan.FromSeconds(_ExpireTime));
            }

        }
    }
}
