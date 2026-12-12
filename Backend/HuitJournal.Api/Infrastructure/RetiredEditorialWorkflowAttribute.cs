using HuitJournal.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HuitJournal.Api.Infrastructure;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RetiredEditorialWorkflowAttribute : Attribute, IResourceFilter
{
    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        if (!EditorialFeatureScope.ExtendedEditorialWorkflows)
            context.Result = new ObjectResult(new { code = "WorkflowRemoved", message = EditorialFeatureScope.RemovedWorkflowMessage })
            { StatusCode = StatusCodes.Status410Gone };
    }

    public void OnResourceExecuted(ResourceExecutedContext context) { }
}
