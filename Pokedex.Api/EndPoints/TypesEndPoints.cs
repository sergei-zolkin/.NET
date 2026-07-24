using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Data;
using Pokedex.Api.Dtos;

namespace Pokedex.Api.EndPoints;

public static class TypesEndpoints
{
    public static void MapTypesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/types");

        // GET /types
        group.MapGet("/", async (PokedexContext dbContext) =>
            await dbContext.Types
                           .Select(type => new PokemonTypeDTO(
                               Id: type.Id, 
                               Name: type.Name
                           )).AsNoTracking().ToListAsync()
        );
    }
}