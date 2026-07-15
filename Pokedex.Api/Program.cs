using Pokedex.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.AddPokedexDb();

var app = builder.Build();

app.MigrateDb();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Pokedex API v1"
        );
    });
}

app.MapControllers();

app.Run();