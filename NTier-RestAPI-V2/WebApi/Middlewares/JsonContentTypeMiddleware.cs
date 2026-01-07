using Entities.ErrorModel;
using Presentation.Infrastructure;

namespace WebApi.Middlewares
{
    public class JsonContentTypeMiddleware
    {
        private readonly RequestDelegate _next;

        public JsonContentTypeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint != null)
            {
                var skipValidation = endpoint.Metadata.GetMetadata<SkipJsonValidationAttribute>();
                if (skipValidation != null)
                {
                    await _next(context);
                    return;
                }
            }

            if ((context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put)
                && (string.IsNullOrEmpty(context.Request.ContentType)
                    || !context.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase)))
            {
                context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType;
                context.Response.ContentType = "application/json";

                var error = new ErrorDetails
                {
                    StatusCode = 415,
                    Message = "Only 'JSON' format is accepted."
                };

                await context.Response.WriteAsync(error.ToString());
                return; 
            }

            await _next(context);
        }
    }    
}
            // Alternatif Versiyon ↓↓↓ 
// Tüm Post ve Put isteklerinde JSON doğrulaması yapar. Atlama Yok!

// using Entities.ErrorModel; 
// using Microsoft.AspNetCore.Http; 
// using System.Threading.Tasks; 
// namespace WebApi.Middlewares 
// { 
//     public class JsonContentTypeMiddleware 
//     { 
//         private readonly RequestDelegate _next; 
//         public JsonContentTypeMiddleware(RequestDelegate next) 
//         { 
//             _next = next; 
//         } 
//         public async Task InvokeAsync(HttpContext context) 
//         { 
//             if ((context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put) 
//                 && (string.IsNullOrEmpty(context.Request.ContentType) 
//                 || !context.Request.ContentType
//                 .Contains("application/json", StringComparison.OrdinalIgnoreCase))) 
//                 { 
//                     context.Response.StatusCode = StatusCodes.Status415UnsupportedMediaType; 
//                     context.Response.ContentType = "application/json"; 
//                     var error = new ErrorDetails 
//                     { 
//                         StatusCode = 415, 
//                         Message = "Only 'JSON' format is accepted." 
//                     }; 
//                     await context.Response.WriteAsync(error.ToString()); return; 
//                 } 
//             await _next(context);
//         }
//     }
// }