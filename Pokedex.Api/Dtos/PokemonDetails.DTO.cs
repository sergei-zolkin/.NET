namespace Pokedex.Api.Dtos;

public record class PokemonDetailsDTO(
    int Id,
    string Name,
    int PokemonTypeId,
    int HP,
    int Attack,
    int Defense,
    int SpecialAttack,
    int SpecialDefense,
    int Speed
);
