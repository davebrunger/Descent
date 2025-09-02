namespace WS.Descent.Lib.Dice;

public interface IDie
{
    DieType Type { get; }
    DieColour Colour { get; }
    IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll);
}
