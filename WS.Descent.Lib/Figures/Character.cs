using WS.Descent.Lib.Dice;

namespace WS.Descent.Lib.Figures;

public record Character(
    string Name,
    int Willpower,
    int Might,
    int Knowledge,
    int Awareness,
    int Speed,
    int Health,
    int Stamina,
    ImmutableList<DieColour> DefenceDice
) : Figure(Name, Speed, Health, Stamina, DefenceDice);

