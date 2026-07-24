namespace Pokedex.Api.Dtos;

public record class PokemonDTO(
    int Id,
    string Name,
    string PokemonType,
    int HP,
    int Attack,
    int Defense,
    int SpecialAttack,
    int SpecialDefense,
    int Speed
);
