using DomianLayer.Exceptions;
using Shared.ErrorModels;

namespace ECommerce_Project.CustomMiddleWares
{
    public class CustomExceptionHandlerMiddleWare
    {
        private RequestDelegate _Next;
        private ILogger<CustomExceptionHandlerMiddleWare> _logger;

        public CustomExceptionHandlerMiddleWare(RequestDelegate Next,ILogger<CustomExceptionHandlerMiddleWare> logger)
        {
            _Next=Next;
            _logger=logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _Next.Invoke(httpContext);
                await HandleNotFoundEndPoint(httpContext);
            }
            catch (Exception ex)
            {
                await HandelExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandelExceptionAsync(HttpContext httpContext, Exception ex)
        {
            _logger.LogError(ex, "Somthing Went Wrong");
            httpContext.Response.StatusCode=ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError

            };
            httpContext.Response.ContentType="application/json";
            var Response = new ErrorToReturn()
            {
                StatusCode=httpContext.Response.StatusCode,
                ErrorMessage=ex.Message
            };
            await httpContext.Response.WriteAsJsonAsync(Response);
        }

        private static async Task HandleNotFoundEndPoint(HttpContext httpContext)
        {
            if (httpContext.Response.StatusCode==StatusCodes.Status404NotFound)
            {
                var Response = new ErrorToReturn()
                {
                    StatusCode=StatusCodes.Status404NotFound,
                    ErrorMessage=$"the end point {httpContext.Request.Path} is not found"
                };
                await httpContext.Response.WriteAsJsonAsync(Response);
            }
        }
    }
}
