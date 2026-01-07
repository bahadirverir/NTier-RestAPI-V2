using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Abstract;

public class ValidateEntityIdFilter : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Route'taki id'yi al
        if (!context.ActionArguments.TryGetValue("id", out var idObj) || idObj is not int id)
        {
            await next();
            return;
        }

        // Controller adını al (Örn: JobsController → Jobs)
        var controllerName = context.RouteData.Values["controller"]?.ToString();
        if (controllerName == null)
        {
            await next();
            return;
        }

        // Controller adından entity adı çıkar (Jobs → Job)
        var entityName = controllerName.TrimEnd('s');

        var uow = context.HttpContext.RequestServices.GetService<IUnitOfWork>();

        if (uow == null)
        {
            await next();
            return;
        }

        // UoW içinden repository property’sini bul
        var repoProp = uow.GetType().GetProperty(entityName + "s");
        if (repoProp == null)
        {
            await next();
            return;
        }

        dynamic repository = repoProp.GetValue(uow);

        var entity = await repository.GetByIdAsync(id, false);

        if (entity == null)
        {
            context.Result = new NotFoundObjectResult(new
            {
                StatusCode = 404,
                Message = $"{entityName} with id {id} not found"
            });
            return;
        }

        await next();
    }
}
