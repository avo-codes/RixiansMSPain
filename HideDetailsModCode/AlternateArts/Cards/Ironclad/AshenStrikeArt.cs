using MegaCrit.Sts2.Core.Models.Cards;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class AshenStrikeArt : AlternateCardArt<AshenStrike>
{
//    static CardImg Base { get; } = new("ironclad/ashen_strike");
    static CardImg Exausted_1 { get; } = new("ironclad/ashen_strike_1");
    static CardImg Exausted_5 { get; } = new("ironclad/ashen_strike_5");
    static CardImg Lethal { get; } = new("ironclad/ashen_strike_lethal");
//    static CardImg Base_Plus { get; } = new("ironclad/ashen_strike");
    static CardImg Exausted_1_Plus { get; } = new("ironclad/ashen_strike_plus_1");
    static CardImg Exausted_5_Plus { get; } = new("ironclad/ashen_strike_plus_5");
    static CardImg Lethal_Plus { get; } = new("ironclad/ashen_strike_plus_lethal");


    public override CardImg? Get(AshenStrike card)
    {
        if (card == null || card.IsInCardRewardScreen ||
        card.Owner == null || card.Owner.PlayerCombatState == null ||
        card.Owner.PlayerCombatState.ExhaustPile == null) return null;

        var Target = card.Node?._previewTarget ?? card.CurrentTarget;

        if (Target != null)
        {
            decimal damage = card.DynamicVars.CalculatedDamage.PreviewValue;
            if (damage.CompareTo(new decimal(Target.MaxHp)) >= 0)
                return card.IsUpgraded ? Lethal_Plus : Lethal;
        }
 

        switch (card.Owner.PlayerCombatState.ExhaustPile.Cards.Count)
        {
            case 0: return null;
            case > 0 and < 5: return card.IsUpgraded ? Exausted_1_Plus : Exausted_1;
            default: return card.IsUpgraded ? Exausted_5_Plus : Exausted_5;
        }
    }
}
