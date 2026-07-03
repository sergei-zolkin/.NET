using Pokedex.Api.Dtos;

namespace Pokedex.Api.EndPoints;

public static class PokemonsEndPoints
{

    const string GetPokemonEndPoint = "GetPokemon";

    private static readonly List<PokemonDTO> pokemons = [
    new (1, "Bubasaur", "Grass", 45, 49, 49, 65, 65, 45),
    new (2, "Charmander", "Fire", 39, 52, 43, 60, 50, 65),
    new (3, "Squirtle", "Water", 44, 48, 65, 50, 64, 43),
    new (4, "Caterpie", "Bug", 45, 30, 35, 20, 20, 45),
    new (5, "Pidgey", "Normal", 40, 45, 40, 35, 35, 56),
    new (6, "Pikachu", "Electric", 35, 55, 40, 50, 50, 90)
    ];

    public static void MapPokemonsEndPoints(this WebApplication app)
    {
        // GET /pokemons - get all of the pokemons
        app.MapGet("/pokemons", () => pokemons);

        // GET /pokemons/1 - get the first pokemon
        app.MapGet(
            "/pokemons/{id}",
            (int id) => 
            {
                var pokemon = pokemons.Find(pokemon => pokemon.Id == id);

                return pokemon is null ? Results.NotFound() : Results.Ok(pokemon);
            }
        ).WithName(GetPokemonEndPoint);

        // POST /pokemons - create a new pokemon
        app.MapPost("/pokemons", (CreatePokemonDTO newPokemon) => 
        {
            PokemonDTO pokemon = new (
                pokemons.Count + 1,
                newPokemon.Name,
                newPokemon.Type,
                newPokemon.HP,
                newPokemon.Attack,
                newPokemon.Defense,
                newPokemon.SpecialAttack,
                newPokemon.SpecialDefense,
                newPokemon.Speed
            );

            pokemons.Add(pokemon);

            return Results.AcceptedAtRoute(
                GetPokemonEndPoint, new {id = pokemon.Id}, pokemon
            );
        });


        // PUT /pokemons/1 - update the pokemon with id 1
        app.MapPut("/pokemons/{id}", (int id, UpdatePokemonDTO updatedPokemon) =>
        {
            int index = pokemons.FindIndex(pokemon => pokemon.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            pokemons[index] = new PokemonDTO(
                Id: id,
                Name: updatedPokemon.Name,
                Type: updatedPokemon.Type,
                HP: updatedPokemon.HP,
                Attack: updatedPokemon.Attack,
                Defense: updatedPokemon.Defense,
                SpecialAttack: updatedPokemon.SpecialAttack,
                SpecialDefense: updatedPokemon.SpecialDefense,
                Speed: updatedPokemon.Speed
            );

            return Results.NoContent();
        });

        app.MapDelete("/pokemons/{id}", (int id) =>
        {
            pokemons.RemoveAll(pokemon => pokemon.Id == id);

            return Results.NoContent();
        });
    }
}