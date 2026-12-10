using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute: ActionFilterAttribute
    {
        private readonly int _timeToLiveSeconds;
        public RedisCacheAttribute(int timeToLiveSeconds)
        {
            _timeToLiveSeconds = timeToLiveSeconds;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service From DI Container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheServices>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            // Check If Cached Data Exists
            var cached = await cacheService.GetAsync(cacheKey);

            // If Exists, Return Cached Data and Skip Action Execution
            if(!string.IsNullOrEmpty(cached))
            {
                context.Result = new ContentResult()
                {
                    Content = cached,
                    ContentType = "application/json",
                    StatusCode = 200
                };
                return;
            }

            // If Not Exists, Execute Action and Cache Result if 200 OK Response
            var Executed = await next.Invoke();
            if(Executed.Result is OkObjectResult { Value: not null} ok)
                await cacheService.SetAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_timeToLiveSeconds));
            return;
        }

        private static string CreateCacheKey(HttpRequest request)
        {
            // Path
            // api/Product
            var key = new StringBuilder();
            key.Append(request.Path).Append("?");

            foreach (var (k, value) in request.Query.OrderBy(x => x.Key))
            {
                key.Append(k).Append("=").Append(value).Append("&");
            }

            return key.ToString();
        }
    }
}