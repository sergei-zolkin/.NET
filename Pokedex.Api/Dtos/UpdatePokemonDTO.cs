using System.ComponentModel.DataAnnotations;

namespace Pokedex.Api.Dtos;

public record class UpdatePokemonDTO(
    [Required][StringLength(20)] string Name,
    [Required][StringLength(20)] string Type,
    [Range(1, 100)] int HP,
    [Range(1, 100)] int Attack,
    [Range(1, 100)] int Defense,
    [Range(1, 100)] int SpecialAttack,
    [Range(1, 100)] int SpecialDefense,
    [Range(1, 100)] int Speed
);