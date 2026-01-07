using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Entities.ErrorModel;

namespace Presentation.ActionFilters
{
    public class UnprocessableEntityFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var param = context.ActionArguments
                .Values
                .FirstOrDefault(v => v != null && v.GetType().Name.Contains("Dto", StringComparison.OrdinalIgnoreCase));

            if (param == null)
            {
                context.Result = new BadRequestObjectResult(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Bad Request."
                });
                return;
            }

            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(ms => ms.Value?.Errors.Count > 0)
                    .Select(ms => new
                    {
                        Field = ms.Key,
                        Errors = ms.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                context.Result = new ObjectResult(new ErrorDetails
                {
                    StatusCode = 422,
                    Message = errors  
                })
                {
                    StatusCode = 422
                };
            }
        }
    }
}
