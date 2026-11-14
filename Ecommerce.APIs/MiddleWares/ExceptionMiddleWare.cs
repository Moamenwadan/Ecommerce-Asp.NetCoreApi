using Ecommerce.APIs.Response;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;

namespace Ecommerce.APIs.MiddleWares
{
    public class ExceptionMiddleWare
    {
        public RequestDelegate _next { get; set; }
        public ILogger<ExceptionMiddleWare> _logger { get; set; }
        public IHostEnvironment _env { get; set; }
public ExceptionMiddleWare(RequestDelegate next,ILogger<ExceptionMiddleWare> logger,IHostEnvironment env)
        {
            _next = next;
            _logger= logger;
            _env = env;
        }


        public async Task InvokeAsync(HttpContext context) {

            try
            {
             await _next.Invoke(context);
            }
            catch (Exception ex) {

                 _logger.LogError(ex,ex.Message);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";
                var response = _env.IsDevelopment() ?
                    new ApiInternalSreverErrorResponse(500, ex.Message, ex.StackTrace.ToString()) :
                     new ApiInternalSreverErrorResponse(500);
                var finalresponse = JsonSerializer.Serialize(response);
                context.Response.WriteAsync(finalresponse);





            }


        }
    }
}
