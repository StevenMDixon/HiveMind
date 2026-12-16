using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints.TransitionTemplates;

public class Delete
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:int}", Handle).WithName("DeleteTransitionTemplatesById");
    }

    public static Results<Ok, NotFound> Handle(ITransitionTemplateService transitionTemplateService, [FromRoute] int Id)
    {
        var transitionTemplate = transitionTemplateService.GetById(Id);

        if (transitionTemplate == null)
        {
            return TypedResults.NotFound();
        }

        transitionTemplateService.Delete(transitionTemplate);
        return TypedResults.Ok();
    }
}
