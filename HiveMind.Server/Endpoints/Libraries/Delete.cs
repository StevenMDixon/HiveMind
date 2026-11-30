using HiveMind.Server.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace HiveMind.Server.Endpoints.Libraries;

public class Delete
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/{id:int}", Handle);
    }
    public static async Task<Results<Ok, NotFound>> Handle(ILibraryService libraryService, [FromRoute] int id)
    {
        var library = libraryService.GetById(id);
        if (library is null)
        {
            return TypedResults.NotFound();
        }
        
        libraryService.Delete(library);

        return TypedResults.Ok();
    }
}
