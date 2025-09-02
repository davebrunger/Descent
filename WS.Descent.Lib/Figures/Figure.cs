using WS.Descent.Lib.Dice;

namespace WS.Descent.Lib.Figures;

public record Figure(
    string Name,
    int Speed, 
    int Health, 
    int Stamina, 
    ImmutableList<DieColour> DefenceDice);
