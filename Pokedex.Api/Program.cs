using Pokedex.Api.Data;
using Pokedex.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.EndPoints;
using Pokedex.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddPokedexDb();
 
var app = builder.Build();

app.MapPokemonsEndPoints();
app.MapTypesEndpoints();

app.MigrateDb();

app.Run(); 