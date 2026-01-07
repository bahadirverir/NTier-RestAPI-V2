using Microsoft.Net.Http.Headers;
using Entities.ErrorModel;

namespace WebApi.Middlewares
{
    public class NotAcceptableMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly string[] _supportedMediaTypes = new[]
        {
            "*/*",
            "application/json",
            "text/csv",
            "application/xml"
        };

        public NotAcceptableMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (HttpMethods.IsGet(context.Request.Method))
            {
                var acceptHeader = context.Request.Headers[HeaderNames.Accept].ToString();

                if (!string.IsNullOrEmpty(acceptHeader))
                {
                    bool isValid = _supportedMediaTypes
                        .Any(mediaType => acceptHeader.Contains(mediaType, StringComparison.OrdinalIgnoreCase));

                    if (!isValid)
                    {
                        context.Response.StatusCode = StatusCodes.Status406NotAcceptable;
                        context.Response.ContentType = "application/json";

                        var error = new ErrorDetails
                        {
                            StatusCode = 406,
                            Message = $"The Requested Content-Type '{acceptHeader}' İs Not Acceptable"
                        };
                        
                        await context.Response.WriteAsync(error.ToString());
                        return; 
                    }
                }
            }
            await _next(context);
        }
    }
}
