using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.Data;
using Pokedex.Api.Dtos;
using Pokedex.Api.Models;

namespace Pokedex.Api.Controllers;

[ApiController]
[Route("pokemons")]
public class PokemonsController : ControllerBase
{
    private readonly PokedexContext _dbContext;

    public PokemonsController(PokedexContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET /pokemons
    [HttpGet]
    [ProducesResponseType(typeof(List<PokemonDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PokemonDTO>>> GetAll(
        [FromQuery] int? pokemonTypeId,
        [FromQuery] string? searchKey,
        [FromQuery] string? sortBy,
        [FromQuery] bool descending = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Pokemons.AsNoTracking();

        if (pokemonTypeId is not null)
        {
            query = query.Where(
                pokemon => pokemon.PokemonTypeId == pokemonTypeId.Value
            );
        }

        if (!string.IsNullOrWhiteSpace(searchKey))
        {
            string normalizedSearch = searchKey.Trim().ToLower();

            query = query.Where(
                pokemon => pokemon.Name.ToLower().Contains(normalizedSearch)
            );
        }

        var sortSelector = GetSortSelector(sortBy);

        query = descending
            ? query.OrderByDescending(sortSelector)
            : query.OrderBy(sortSelector);

        var pokemons = await query
            .Select(pokemon => new PokemonDTO(
                pokemon.Id,
                pokemon.Name,
                pokemon.PokemonType.Name,
                pokemon.HP,
                pokemon.Attack,
                pokemon.Defense,
                pokemon.SpecialAttack,
                pokemon.SpecialDefense,
                pokemon.Speed
            ))
            .ToListAsync(cancellationToken);

        return Ok(pokemons);
    }

    // GET /pokemons/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PokemonDetailsDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PokemonDetailsDTO>> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var pokemon = await _dbContext.Pokemons
            .AsNoTracking()
            .Where(pokemon => pokemon.Id == id)
            .Select(pokemon => new PokemonDetailsDTO(
                pokemon.Id,
                pokemon.Name,
                pokemon.PokemonTypeId,
                pokemon.HP,
                pokemon.Attack,
                pokemon.Defense,
                pokemon.SpecialAttack,
                pokemon.SpecialDefense,
                pokemon.Speed
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (pokemon is null)
        {
            return NotFound();
        }

        return Ok(pokemon);
    }

    // POST /pokemons
    [HttpPost]
    [ProducesResponseType(typeof(PokemonDetailsDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PokemonDetailsDTO>> Create(
        CreatePokemonDTO newPokemon,
        CancellationToken cancellationToken = default)
    {
        bool typeExists = await PokemonTypeExists(
            newPokemon.PokemonTypeId,
            cancellationToken
        );

        if (!typeExists)
        {
            return BadRequest(new
            {
                message = $"Pokemon type {newPokemon.PokemonTypeId} does not exist."
            });
        }

        var pokemon = new Pokemon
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

        _dbContext.Pokemons.Add(pokemon);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var pokemonDto = new PokemonDetailsDTO(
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

        return CreatedAtAction(
            nameof(GetById),
            new { id = pokemon.Id },
            pokemonDto
        );
    }

    // PUT /pokemons/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        UpdatePokemonDTO updatedPokemon,
        CancellationToken cancellationToken = default)
    {
        var existingPokemon = await _dbContext.Pokemons
            .FirstOrDefaultAsync(
                pokemon => pokemon.Id == id,
                cancellationToken
            );

        if (existingPokemon is null)
        {
            return NotFound();
        }

        bool typeExists = await PokemonTypeExists(
            updatedPokemon.PokemonTypeId,
            cancellationToken
        );

        if (!typeExists)
        {
            return BadRequest(new
            {
                message = $"Pokemon type {updatedPokemon.PokemonTypeId} does not exist."
            });
        }

        existingPokemon.Name = updatedPokemon.Name;
        existingPokemon.PokemonTypeId = updatedPokemon.PokemonTypeId;
        existingPokemon.HP = updatedPokemon.HP;
        existingPokemon.Attack = updatedPokemon.Attack;
        existingPokemon.Defense = updatedPokemon.Defense;
        existingPokemon.SpecialAttack = updatedPokemon.SpecialAttack;
        existingPokemon.SpecialDefense = updatedPokemon.SpecialDefense;
        existingPokemon.Speed = updatedPokemon.Speed;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    // PATCH /pokemons/1
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Modify(
        int id,
        ModifyPokemonDTO modifiedPokemon,
        CancellationToken cancellationToken = default)
    {
        var existingPokemon = await _dbContext.Pokemons
            .FirstOrDefaultAsync(
                pokemon => pokemon.Id == id,
                cancellationToken
            );

        if (existingPokemon is null)
        {
            return NotFound();
        }

        if (modifiedPokemon.PokemonTypeId is int newTypeId)
        {
            bool typeExists = await PokemonTypeExists(
                newTypeId,
                cancellationToken
            );

            if (!typeExists)
            {
                return BadRequest(new
                {
                    message = $"Pokemon type {newTypeId} does not exist."
                });
            }
        }

        existingPokemon.Name =
            modifiedPokemon.Name ?? existingPokemon.Name;

        existingPokemon.PokemonTypeId =
            modifiedPokemon.PokemonTypeId ?? existingPokemon.PokemonTypeId;

        existingPokemon.HP =
            modifiedPokemon.HP ?? existingPokemon.HP;

        existingPokemon.Attack =
            modifiedPokemon.Attack ?? existingPokemon.Attack;

        existingPokemon.Defense =
            modifiedPokemon.Defense ?? existingPokemon.Defense;

        existingPokemon.SpecialAttack =
            modifiedPokemon.SpecialAttack ?? existingPokemon.SpecialAttack;

        existingPokemon.SpecialDefense =
            modifiedPokemon.SpecialDefense ?? existingPokemon.SpecialDefense;

        existingPokemon.Speed =
            modifiedPokemon.Speed ?? existingPokemon.Speed;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    // DELETE /pokemons/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        int deletedRows = await _dbContext.Pokemons
            .Where(pokemon => pokemon.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedRows == 0)
        {
            return NotFound();
        }

        return NoContent();
    }

    private async Task<bool> PokemonTypeExists(
        int pokemonTypeId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Types.AnyAsync(
            type => type.Id == pokemonTypeId,
            cancellationToken
        );
    }

    private static Expression<Func<Pokemon, int>> GetSortSelector(
        string? sortBy)
    {
        return sortBy?.ToLowerInvariant() switch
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