using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Models;

namespace Pokedex.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider
                             .GetRequiredService<PokedexContext>();

        dbContext.Database.Migrate();
    }

    public static void AddPokedexDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("Pokedex");
        
        builder.Services.AddScoped<PokedexContext>();
        builder.Services.AddSqlite<PokedexContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<PokemonType>().Any())
                {
                    context.Set<PokemonType>().AddRange(
                        new PokemonType {Name="Grass"},
                        new PokemonType {Name="Fire"},
                        new PokemonType {Name="Water"},
                        new PokemonType {Name="Bug"},
                        new PokemonType {Name="Normal"},
                        new PokemonType {Name="Electric"},
                        new PokemonType {Name="Poison"}
                    );

                    context.SaveChanges();
                }

            })
        );
    }
}
