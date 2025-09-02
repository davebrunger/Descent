using WS.Descent.Lib.Dice;

namespace WS.Descent.Lib.Figures;

public record Monster(
    string Name,
    MonsterType Type,
    Tier Tier,
    MonsterSize Size,
    ImmutableList<MonsterTrait> Traits,
    int Speed,
    int Health,
    int Stamina,
    ImmutableList<DieColour> AttackDice,
    ImmutableList<DieColour> DefenceDice,
    ImmutableList<SpecialAction> SpecialActions,
    ImmutableList<SpecialAbility> SpecialAbilities,
    ImmutableList<SurgeOption> SurgeOptions
) : Figure(Name, Speed, Health, Stamina, DefenceDice);