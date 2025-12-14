using Microsoft.AspNetCore.Mvc.Filters;


namespace CorrectionTodo.Filters
{
    public class LoggingFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            
            var startTime = DateTime.Now;

           
            await next();

            var endTime = DateTime.Now;

            var controllerName = context.Controller.GetType().Name.Replace("Controller", "");
            var actionName = context.ActionDescriptor.DisplayName;
            var userName = context.HttpContext.User.Identity.Name ?? "Anonymous";
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            
            var logMessage = $"[{timestamp}] - {userName} - {controllerName} - {actionName}";

           
            await WriteToLogFile(logMessage);
        }

        private async Task WriteToLogFile(string message)
        {
           
            var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            
            var logFilePath = Path.Combine(logDirectory, "actions.log");

            await File.AppendAllTextAsync(logFilePath, message + Environment.NewLine);
        }
    }
}


