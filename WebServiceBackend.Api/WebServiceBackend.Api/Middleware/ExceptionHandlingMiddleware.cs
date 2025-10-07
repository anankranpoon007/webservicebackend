using System.Net;
using System.Threading.Tasks;

namespace WebServiceBackend.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.StatusCode =(int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var json = "";
            return context.Response.WriteAsync(json);
        }
    }
}
