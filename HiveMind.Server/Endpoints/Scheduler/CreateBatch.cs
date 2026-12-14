using HiveMind.Server.Domain.Scheduler.Batches;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints.Scheduler;

public class CreateBatch
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/batches", Handle)
            .WithName("CreateBatch");
    }

    public record Request(
        DateOnly StartDate,
        DateOnly EndDate,
        int ProgramStrategyId
    );
    
    public static Results<Ok<int>, NoContent, ValidationProblem> Handle(IBatchService batchService, IProgramStrategyService programStrategyService, [FromBody] Request request)
    {
        var startDate = request.StartDate;
        var endDate = request.EndDate;
        var program = programStrategyService.GetById(request.ProgramStrategyId);

        if (program == null)
        {
            return TypedResults.NoContent();
        }

        var batch = BatchGenerator.Generate(program, startDate, endDate);

        batchService.Create(batch);

        return TypedResults.Ok(batch.Id);
    }
}
