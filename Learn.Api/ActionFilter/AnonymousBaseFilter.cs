
using Microsoft.AspNetCore.Mvc.Filters;

namespace Learn.API.ActionFilter
{
   

    public class AnonymousBaseFilter : IAsyncActionFilter
    {


        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {


            await next();

        }



    }
}
