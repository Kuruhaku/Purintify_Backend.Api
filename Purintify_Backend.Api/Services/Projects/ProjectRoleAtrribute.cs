using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Purintify_Backend.Api.Models;
using Purintify_Backend.Api.Services.Extension;

namespace Purintify_Backend.Api.Services.Projects;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RequireProjectRoleAttribute(ProjectRole minimum) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!int.TryParse(context.RouteData.Values["projectId"]?.ToString(), out var projectId))
        {
            context.Result = new BadRequestResult();
            return;
        }

        var access = context.HttpContext.RequestServices.GetRequiredService<IProjectAccessService>();
        if (!await access.HasMinimumRoleAsync(projectId, context.HttpContext.User.GetUserId(), minimum))
        {
            context.Result = new ForbidResult();
            return;
        }

        await next();
    }
}
