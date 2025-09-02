namespace WS.Descent.Lib.Dice;

public class Blue : IDie
{
    public DieType Type => DieType.Attack;

    public DieColour Colour => DieColour.Blue;

    public IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll)
    {
        return roll.Match<IEnumerable<DieSymbol>>(
            () => [DieSymbol.Miss],
            () => [DieSymbol.Range(OneToSix.Two), DieSymbol.Heart, DieSymbol.Heart, DieSymbol.Surge],
            () => [DieSymbol.Range(OneToSix.Three), DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Range(OneToSix.Four), DieSymbol.Heart, DieSymbol.Heart],
            () => [DieSymbol.Range(OneToSix.Five), DieSymbol.Heart],
            () => [DieSymbol.Range(OneToSix.Six), DieSymbol.Heart, DieSymbol.Surge]
        );
    }
}
