using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Data;
using Pokedex.Api.Dtos;
using Pokedex.Api.Models;

namespace Pokedex.Api.EndPoints;

public static class PokemonsEndPoints
{

    const string GetPokemonEndPoint = "GetPokemon";

    public static void MapPokemonsEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("/pokemons");
        // GET /pokemons - get all of the pokemons
        group.MapGet("/", async (
            int? pokemonTypeId, 
            string? searchKey, 
            string? sortBy,
            bool? descending,
            PokedexContext? dbContext) =>
        {
            var query = dbContext.Pokemons.AsNoTracking().AsQueryable();
            
            if (pokemonTypeId is not null)
            {
                query = query.Where(pokemon => pokemon.PokemonTypeId == pokemonTypeId);
            }

            if (searchKey is not null)
            {
                query = query.Where(pokemon => pokemon.Name.ToLower().Contains(searchKey.ToLower()));
            }

            var sortParameter = GetValidSortParameter(sortBy);
            bool descendingSort = descending ?? false;
            query = descendingSort ? query.OrderByDescending(sortParameter) : query.OrderBy(sortParameter);
            
            return await query.Select(pokemon =>
                    new PokemonDTO(
                        pokemon.Id,
                        pokemon.Name,
                        pokemon.PokemonType.Name,
                        pokemon.HP,
                        pokemon.Attack,
                        pokemon.Defense,
                        pokemon.SpecialAttack,
                        pokemon.SpecialDefense,
                        pokemon.Speed
                    )).AsNoTracking().ToListAsync();
        });

        // GET /pokemons/1 - get the first pokemon
        group.MapGet("/{id}", async (int id, PokedexContext dbContext) => 
            {
                var pokemon = await dbContext.Pokemons.FindAsync(id);

                return pokemon is null ? Results.NotFound() : Results.Ok(
                    new PokemonDetailsDTO(
                        pokemon.Id,
                        pokemon.Name,
                        pokemon.PokemonTypeId,
                        pokemon.HP,
                        pokemon.Attack,
                        pokemon.Defense,
                        pokemon.SpecialAttack,
                        pokemon.SpecialDefense,
                        pokemon.Speed
                    )
                );
            }
        ).WithName(GetPokemonEndPoint);

        // POST /pokemons - create a new pokemon
        group.MapPost("/", async (CreatePokemonDTO newPokemon, PokedexContext dbContext) => 
        {
            Pokemon pokemon = new ()
            {
                Name = newPokemon.Name,
                PokemonTypeId = newPokemon.PokemonTypeId,
                HP = newPokemon.HP,
                Attack = newPokemon.Attack,
                Defense = newPokemon.Defense,
                SpecialAttack = newPokemon.SpecialAttack,
                SpecialDefense = newPokemon.SpecialDefense,
                Speed = newPokemon.Speed
            };

            dbContext.Pokemons.Add(pokemon);
            await dbContext.SaveChangesAsync();

            PokemonDetailsDTO pokemonDTO = new (
                pokemon.Id,
                pokemon.Name, 
                pokemon.PokemonTypeId,
                pokemon.HP,
                pokemon.Attack,
                pokemon.Defense,
                pokemon.SpecialAttack,
                pokemon.SpecialDefense,
                pokemon.Speed
            );

            return Results.AcceptedAtRoute(
                GetPokemonEndPoint, new {id = pokemonDTO.Id}, pokemonDTO
            );
        });


        // PUT /pokemons/1 - update the pokemon with id 1
        group.MapPut("/{id}", async (
            int id, 
            UpdatePokemonDTO updatedPokemon,
            PokedexContext dbContext) =>
        {
            var existingPokemon = await dbContext.Pokemons.FindAsync(id);

            if (existingPokemon is null)
            {
                return Results.NotFound();
            }

            existingPokemon.Name = updatedPokemon.Name;
            existingPokemon.PokemonTypeId = updatedPokemon.PokemonTypeId;
            existingPokemon.HP = updatedPokemon.HP;
            existingPokemon.Attack = updatedPokemon.Attack;
            existingPokemon.Defense = updatedPokemon.Defense;
            existingPokemon.SpecialAttack = updatedPokemon.SpecialAttack;
            existingPokemon.SpecialDefense = updatedPokemon.SpecialDefense;
            existingPokemon.Speed = updatedPokemon.Speed;
            
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        // PATCH /pokemons/1 - modify the first pokemon
        group.MapPatch("/{id}", async (
            int id,
            ModifyPokemonDTO modifiedPokemon,
            PokedexContext dbContext) =>
        {
            var existingPokemon = await dbContext.Pokemons.FindAsync(id);

            if (existingPokemon is null)
            {
                return Results.NotFound();
            }

            existingPokemon.Name = modifiedPokemon.Name ?? existingPokemon.Name;
            existingPokemon.PokemonTypeId = modifiedPokemon.PokemonTypeId ?? existingPokemon.PokemonTypeId;
            existingPokemon.HP = modifiedPokemon.HP ?? existingPokemon.HP;
            existingPokemon.Attack = modifiedPokemon.Attack ?? existingPokemon.Attack;
            existingPokemon.Defense = modifiedPokemon.Defense ?? existingPokemon.Defense;
            existingPokemon.SpecialAttack = modifiedPokemon.SpecialAttack ?? existingPokemon.SpecialAttack;
            existingPokemon.SpecialDefense = modifiedPokemon.SpecialDefense ?? existingPokemon.SpecialDefense;
            existingPokemon.Speed = modifiedPokemon.Speed ?? existingPokemon.Speed;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        }
            );

        group.MapDelete("/{id}", async (int id, PokedexContext dbContext) =>
        {
            await dbContext.Pokemons.Where(pokemon => pokemon.Id == id)
                              .ExecuteDeleteAsync();

            return Results.NoContent();
        });
        
    }

    private static Expression<Func<Pokemon, int>> GetValidSortParameter(string? sortBy)
    {
        return sortBy?.ToLower() switch
        {
            "hp" => pokemon => pokemon.HP,
            "attack" => pokemon => pokemon.Attack,
            "defense" => pokemon => pokemon.Defense,
            "specialattack" => pokemon => pokemon.SpecialAttack,
            "specialdefense" => pokemon => pokemon.SpecialDefense,
            "speed" => pokemon => pokemon.Speed,
            _ => pokemon => pokemon.Id
        };
    }
}