using System.Net;
using System.Text.Json; 
using RentACar.Core.Utilities.Results;

namespace RentACar.WebApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception e)
            {
                await HandleExceptionAsync(httpContext, e);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var result = new ErrorResult("Sistemsel bir hata oluştu: " + exception.Message);

            // Result nesnesini JSON formatına çevirip gönderiyoruz
            var jsonResult = JsonSerializer.Serialize(result);

            return context.Response.WriteAsync(jsonResult);
        }
    }
}