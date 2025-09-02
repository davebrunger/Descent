namespace WS.Descent.Lib.Dice;

public class Yellow : IDie
{
    public DieType Type => DieType.Power;

    public DieColour Colour => DieColour.Yellow;

    public IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll)
    {
        return roll.Match<IEnumerable<DieSymbol>>(
            () => [DieSymbol.Range(OneToSix.One), DieSymbol.Surge],
            () => [DieSymbol.Range(OneToSix.One), DieSymbol.Heart],
            () => [DieSymbol.Range(OneToSix.Two), DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Surge],
            () => [DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Heart, DieSymbol.Heart, DieSymbol.Surge]
        );
    }
}
