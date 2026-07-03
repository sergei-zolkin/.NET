using Pokedex.Api.Dtos;
using Pokedex.Api.EndPoints;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapPokemonsEndPoints();

app.Run(); 