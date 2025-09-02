namespace WS.Descent.Lib.Dice;

public class Green : IDie
{
    public DieType Type => DieType.Power;

    public DieColour Colour => DieColour.Green;

    public IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll)
    {
        return roll.Match<IEnumerable<DieSymbol>>(
            () => [DieSymbol.Heart],
            () => [DieSymbol.Surge],
            () => [DieSymbol.Range(OneToSix.One), DieSymbol.Surge],
            () => [DieSymbol.Range(OneToSix.One), DieSymbol.Heart],
            () => [DieSymbol.Surge, DieSymbol.Heart],
            () => [DieSymbol.Range(OneToSix.One), DieSymbol.Heart, DieSymbol.Surge]
        );
    }
}
