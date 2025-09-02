namespace WS.Descent.Lib.Dice;

public class Grey : IDie
{
    public DieType Type => DieType.Defence;

    public DieColour Colour => DieColour.Grey;

    public IEnumerable<DieSymbol> GetDieSymbols(OneToSix roll)
    {
        return roll.Match<IEnumerable<DieSymbol>>(
            () => [],
            () => [DieSymbol.Shield],
            () => [DieSymbol.Shield],
            () => [DieSymbol.Shield],
            () => [DieSymbol.Shield, DieSymbol.Shield],
            () => [DieSymbol.Shield, DieSymbol.Shield, DieSymbol.Shield]
        );
    }
}
