using WS.Descent.Lib.Dice;
using WS.Descent.Lib.Figures;

namespace WS.Descent.Lib.Equipment;

public record Item(
    string Name,
    ImmutableList<DieColour> AttackDice,
    ImmutableList<DieColour> DefenceDice,
    Option<Range> Range,
    ImmutableList<ItemTrait> Traits,
    ImmutableList<SurgeOption> SurgeOptions,
    ItemSlot ItemSlot,
    int SellGold
);

