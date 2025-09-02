namespace WS.Descent.Lib.Dice;

using DicePoolResult = ImmutableList<(DieColour Colour, ImmutableList<DieSymbol> Result)>;

public class DicePool
{
    private readonly ImmutableList<IDie> dice;

    private DicePool(ImmutableList<IDie> dice)
    {
        this.dice = dice;
    }

    public IEnumerable<DieColour> Dice => dice.Select(d => d.Colour);

    public static DicePool Empty { get; } = new(ImmutableList<IDie>.Empty);

    public DicePool AddDie(DieColour colour)
    {
        return new DicePool(dice.Add(colour.Match<IDie>(
            () => new Blue(),
            () => new Red(),
            () => new Yellow(),
            () => new Green(),
            () => new Brown(),
            () => new Grey(),
            () => new Black()
        )));
    }

    public DicePoolResult Roll(Func<OneToSix> getRoll)
    {
        return dice.Select(d => (d.Colour, d.GetDieSymbols(getRoll()).ToImmutableList())).ToImmutableList();
    }
}

public static class DicePoolResultExtensions
{
    public static bool IsMiss(this DicePoolResult result)
    {
        return result.SelectMany(r => r.Result).Any(s => s.IsMiss);
    }

    public static int GetTotalHearts(this DicePoolResult result)
    {
        return result.SelectMany(r => r.Result).Count(s => s.IsHeart);
    }

    public static int GetTotalSurges(this DicePoolResult result)
    {
        return result.SelectMany(r => r.Result).Count(s => s.IsSurge);
    }

    public static int GetTotalShields(this DicePoolResult result)
    {
        return result.SelectMany(r => r.Result).Count(s => s.IsShield);
    }

    public static int GetTotalRange(this DicePoolResult result)
    {
        return result.SelectMany(r => r.Result).Sum(s => s.Match(() => 0, r => r, () => 0, () => 0, () => 0));
    }

    public static int GetDamage(this DicePoolResult result, int pierce = 0)
    {
        var totalShields = Math.Max(0, GetTotalShields(result) - pierce);
        return Math.Max(0, GetTotalHearts(result) - totalShields);
    }
}
