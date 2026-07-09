using System.ComponentModel.DataAnnotations;

namespace Pokedex.Api.Dtos;

public record class CreatePokemonDTO(
    [Required][StringLength(20)] string Name,
    [Range(1, 10)] int PokemonTypeId,
    [Range(1, 100)] int HP,
    [Range(1, 100)] int Attack,
    [Range(1, 100)] int Defense,
    [Range(1, 100)] int SpecialAttack,
    [Range(1, 100)] int SpecialDefense,
    [Range(1, 150)] int Speed
);