using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Data;
using Pokedex.Api.Dtos;

namespace Pokedex.Api.Controllers;

[ApiController]
[Route("types")]
public class PokemonTypesController : ControllerBase
{
    private readonly PokedexContext _dbContext;

    public PokemonTypesController(PokedexContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET /types
    [HttpGet]
    [ProducesResponseType(
        typeof(List<PokemonTypeDTO>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PokemonTypeDTO>>> GetAll(
        CancellationToken cancellationToken)
    {
        var types = await _dbContext.Types
            .AsNoTracking()
            .Select(type => new PokemonTypeDTO(
                type.Id,
                type.Name
            ))
            .ToListAsync(cancellationToken);

        return Ok(types);
    }
}
