using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using HiveMind.Server.Entities;

namespace HiveMind.Server.Endpoints.TransitionTemplates;

public class Create
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/", Handle)
            .WithName("CreateTransitionTemplate");
    }

    public record CreateRequest(string templateName);

    public static Results<Ok, NoContent, ValidationProblem> Handle(ITransitionTemplateService transitionTemplateService, [FromBody] CreateRequest createRequest)
    {
        transitionTemplateService.Create(new TransitionTemplate() { Name = createRequest.templateName });
        return TypedResults.Ok();
    }
}
