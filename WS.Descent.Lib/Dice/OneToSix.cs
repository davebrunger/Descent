namespace WS.Descent.Lib.Dice;

[Option("One")]
[Option("Two")]
[Option("Three")]
[Option("Four")]
[Option("Five")]
[Option("Six")]
public partial class OneToSix
{
    public static Option<OneToSix> FromInt(int value)
    {
        return value switch
        {
            1 => Option.Some(One),
            2 => Option.Some(Two),
            3 => Option.Some(Three),
            4 => Option.Some(Four),
            5 => Option.Some(Five),
            6 => Option.Some(Six),
            _ => Option.None
        };
    }

    public static implicit operator int(OneToSix oneToSix) => oneToSix.Match(() => 1, () => 2, () => 3, () => 4, () => 5, () => 6);
}
