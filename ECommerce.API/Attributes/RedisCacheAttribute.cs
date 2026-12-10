using Microsoft.AspNetCore.Mvc.Filters;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute: ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

            return ;
        }
    }
}