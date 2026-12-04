using FluentValidation;
using HiveMind.Server.Domain.Enums;
using HiveMind.Server.Entities;
using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints.ProgramStrategies;

public class Update
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/{id:int}", Handle)
            .WithRequestValidation<ProgramStrategyRequest>()
            .WithName("UpdateStrategy")
            .ProducesValidationProblem();
    }

    public class Validator : AbstractValidator<ProgramStrategyRequest>
    {
        public Validator()
        {
            RuleFor(x => x.AdvancedDays).GreaterThanOrEqualTo(0).When(x => x.AdvancedDays != null);
            RuleFor(x => x.Name).NotEmpty().When(x => x.Name != null);
        }
    }

    public record ProgramStrategyRequest(string? Name, int? AdvancedDays, bool? Active, DateOnly? LastScheduleDate,
     ICollection<ProgramStrategyItem> ProgramStrategyItems,
     ICollection<ProgramStrategyEvent> ProgramStrategyEvents, 
     ICollection<ProgramStrategyRotation> ProgramStrategyRotations);

    public record ProgramStrategyItem(int Id, int? ProgramStrategyId, int? LineUpId, LineupSelectionType SelectionType, String SelectionOption);

    public record ProgramStrategyEvent(int Id, int? ProgramStrategyId, string Name, int PromoDays, int QueryId, DateOnly EventDate);

    public record ProgramStrategyRotation(int Id, string Name, int? ProgramStrategyId, int? ShowId, int? Season, DateOnly StartDate, RecurrenceType Recurrence, int Interval);

    public static Results<Ok, NotFound<string>, ValidationProblem> Handle(IProgramStrategyService programStrategyService, [FromRoute] int id, [FromBody] ProgramStrategyRequest request)
    {
        var strategy = programStrategyService.GetById(id);

        if (strategy != null)
        {
            strategy.Name = request.Name ?? strategy.Name;
            strategy.AdvancedDays = request.AdvancedDays ?? strategy.AdvancedDays;
            strategy.Active = request.Active ?? strategy.Active;

            strategy.Lineups = request.ProgramStrategyItems.Select(x => ConvertAndUpdateLineup(strategy.Id, x, strategy.Lineups)).ToList();
            strategy.Events = request.ProgramStrategyEvents.Select(x => ConvertAndUpdateEvent(strategy.Id, x, strategy.Events)).ToList();
            strategy.Rotations = request.ProgramStrategyRotations.Select(x => ConvertAndUpdateRotation(strategy.Id, x, strategy.Rotations)).ToList();

            strategy.LastScheduleDate = request.LastScheduleDate ?? strategy.LastScheduleDate;

            programStrategyService.Update(strategy);
            return TypedResults.Ok();
        }

        return TypedResults.NotFound($"A strategy with the ID: {id} was not found.");
    }

   private static ProgramStrategyLineup ConvertAndUpdateLineup(int parentID, ProgramStrategyItem updatedItem, ICollection<ProgramStrategyLineup>? currentItems)
    {
        var matched = currentItems?.Where(x => x.Id == updatedItem.Id).FirstOrDefault() ?? null;

        if (matched != null)
        {
            matched.SelectionOption = updatedItem.SelectionOption;
            matched.SelectionType = updatedItem.SelectionType;
            matched.LineupId = updatedItem.LineUpId;

            return matched;
        }

        return new ProgramStrategyLineup() { LineupId = updatedItem.LineUpId, SelectionOption = updatedItem.SelectionOption, ProgramStrategyId = parentID, SelectionType = updatedItem.SelectionType };
    }

    private static ProgramEvent ConvertAndUpdateEvent(int parentID, ProgramStrategyEvent updatedItem, ICollection<ProgramEvent>? currentItems)
    {
        var matched = currentItems?.Where(x => x.Id == updatedItem.Id).FirstOrDefault() ?? null;

        if (matched != null)
        {
            matched.QueryId = updatedItem.QueryId;
            matched.Name = updatedItem.Name;
            matched.EventDate = updatedItem.EventDate;
            matched.PromoDays = updatedItem.PromoDays;

            return matched;
        }

        return new ProgramEvent() { ProgramStrategyId = parentID, QueryId = updatedItem.QueryId, Name = updatedItem.Name, EventDate = updatedItem.EventDate, PromoDays = updatedItem.PromoDays };
    }

    private static ProgramRotation ConvertAndUpdateRotation(int parentID, ProgramStrategyRotation updatedItem, ICollection<ProgramRotation>? currentItems)
    {
        var matched = currentItems?.Where(x => x.Id == updatedItem.Id).FirstOrDefault() ?? null;

        if (matched != null)
        {
            matched.Name = updatedItem.Name;
            matched.Season = updatedItem.Season;
            matched.StartDate = updatedItem.StartDate;
            matched.Recurrence = updatedItem.Recurrence;
            matched.Interval = updatedItem.Interval;
            matched.ShowId = updatedItem.ShowId;

            return matched;
        }

        return new ProgramRotation() { ProgramStrategyId = parentID, Name = updatedItem.Name, Season = updatedItem.Season, StartDate = updatedItem.StartDate, Recurrence = updatedItem.Recurrence, Interval = updatedItem.Interval, ShowId = updatedItem.ShowId };
    }
}
