using Microsoft.AspNetCore.Mvc.Filters;

namespace CorrectionTodo.Filters
{
    public class ThemeCookieFilter : IAsyncActionFilter
    {


        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;

            var theme = httpContext.Request.Cookies["ThemePreference"];

           
            if (string.IsNullOrEmpty(theme))
            {
                theme = "light";
            }

            if (context.Controller is Microsoft.AspNetCore.Mvc.Controller controller)
            {
                controller.ViewData["CurrentTheme"] = theme;
                controller.ViewData["IsDarkMode"] = theme == "dark";
            }

            await next();
        }
    }
}
  