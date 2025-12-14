using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CorrectionTodo.Filters
{
    public class AuthenticationCheckFilter  : IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
           // verifer de conx
            if (!context.HttpContext.User.Identity.IsAuthenticated)
            {
                
                context.Result = new RedirectToActionResult("Login", "Account", new
                {
                    returnUrl = context.HttpContext.Request.Path
                });
                return;
            }

            await Task.CompletedTask;
        }
    }

    public class CheckAuthenticationAttribute : TypeFilterAttribute
    {
        public CheckAuthenticationAttribute() : base(typeof(AuthenticationCheckFilter))
        {
        }
    }
}

