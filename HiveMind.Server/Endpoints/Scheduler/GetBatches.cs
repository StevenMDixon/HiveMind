using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Domain.Scheduler.DataProvider;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HiveMind.Server.Endpoints.Scheduler;

public class GetBatches
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/batches", Handle)
            .WithName("GetBatches");
    }

    public record Parameters(
        int? Page,
        int? Count
    );

    public record Batch(
        int Id,
        int ProgramStrategyId,
        DateOnly StartDate,
        DateOnly EndDate,
        BatchStatus Status
    );

    public record Response(
        IEnumerable<Batch> Batches,
        int CurrentPage,
        int PageSize,
        int TotalCount
    );

    public static Results<Ok<Response>, NoContent, ValidationProblem> Handle(IBatchService batchService, [AsParameters] Parameters parameters)
    {
        var batches = batchService.Get();

        var pageSize = parameters.Count ?? 100;
        var currentPage = parameters.Page ?? 1;
        var dataCount = batches.Count();

        return TypedResults.Ok(new Response(
            Batches: batches.Select(b => new Batch(
                Id: b.Id,
                ProgramStrategyId: b.ProgramStrategyId ?? 0,
                StartDate: b.StartDate,
                EndDate: b.EndDate,
                Status: b.Status
            )).Skip((currentPage - 1) * pageSize).Take(pageSize),
            CurrentPage: currentPage,
            PageSize: pageSize,
            TotalCount: dataCount
        ));
    }
}
