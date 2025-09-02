namespace WS.Descent.Lib.Figures;

[Option("Small")]
[Option("Medium")]
[Option("Huge")]
[Option("Massive")]
public partial class MonsterSize
{
    public bool IsLarge => Match(() => false, () => true, () => true, () => true);

    public (int, int) Dimensions => Match(() => (1, 1), () => (1, 2), () => (2, 2), () => (2, 3));
}
