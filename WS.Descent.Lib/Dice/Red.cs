namespace WS.Descent.Lib.Dice;

public class Red : IDie
{
    public DieType Type => DieType.Power;

    public DieColour Colour => DieColour.Red;

    public IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll)
    {
        return roll.Match<IEnumerable<DieSymbol>>(
            () => [DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart, DieSymbol.Heart, DieSymbol.Surge]
        );
    }
}
