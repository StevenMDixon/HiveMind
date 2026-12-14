using HiveMind.Server.Domain.Scheduler.DataProvider;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HiveMind.Server.Endpoints.Scheduler;

public class GetBatchResults
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/batch-results", Handle)
            .WithName("GetBatchResults");
    }

    public record Parameters(
        int? Page,
        int? Count,
        int? ProgramStrategyId
    );

    public record BatchResult(
        int Id,
        int ProgramStrategyId,
        DateOnly Date,
        string FilePath
    );

    public record Response(
        IEnumerable<BatchResult> BatchResults,
        int CurrentPage,
        int PageSize,
        int TotalCount
    );

    public static Results<Ok<Response>, NoContent, ValidationProblem> Handle(IBatchResultService batchResultService, [AsParameters] Parameters parameters)
    {
        var batches = batchResultService.Get();

        var pageSize = parameters.Count ?? 100;
        var currentPage = parameters.Page ?? 1;

        if (parameters.ProgramStrategyId.HasValue)
        {
            batches = batches.Where(b => b.ProgramStrategyId == parameters.ProgramStrategyId.Value);
        }

        var dataCount = batches.Count();

        return TypedResults.Ok(new Response(
            BatchResults: batches.Select(b => new BatchResult(
                Id: b.Id,
                ProgramStrategyId: b.ProgramStrategyId ?? 0,
                Date: b.Date,
                FilePath: b.Path
            )).Skip((currentPage - 1) * pageSize).Take(pageSize),
            CurrentPage: currentPage,
            PageSize: pageSize,
            TotalCount: dataCount
        ));
    }
}
