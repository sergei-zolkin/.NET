using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Models;

namespace Pokedex.Api.Data;

public class PokedexContext: DbContext
{
    public PokedexContext(DbContextOptions<PokedexContext> options)
    : base(options)
    {
    }

    public DbSet<Pokemon> Pokemons => Set<Pokemon>();
    public DbSet<PokemonType> Types => Set<PokemonType>();
}
