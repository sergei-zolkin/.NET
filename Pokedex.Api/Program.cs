using Pokedex.Api.Data;
using Pokedex.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.EndPoints;
using Pokedex.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.AddPokedexDb();
 
var app = builder.Build();

app.MapOpenApi();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapPokemonsEndPoints();
app.MapTypesEndpoints();

app.MigrateDb();

app.Run(); 