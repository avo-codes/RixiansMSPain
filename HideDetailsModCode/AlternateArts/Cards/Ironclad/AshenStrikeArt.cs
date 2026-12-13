using MegaCrit.Sts2.Core.Models.Cards;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class AshenStrikeArt : AlternateCardArt<AshenStrike>
{
    static CardImg Exausted_1 { get; } = new("ironclad/ashen_strike_1");
    static CardImg Exausted_5 { get; } = new("ironclad/ashen_strike_5");
    static CardImg Lethal { get; } = new("ironclad/ashen_strike_lethal");


    public override CardImg? Get(AshenStrike card)
    {
        if (card == null || card.IsInCardRewardScreen ||
        card.Owner == null || card.Owner.PlayerCombatState == null ||
        card.Owner.PlayerCombatState.ExhaustPile == null || card.IsInCardRewardScreen) return null;

        var Target = card.Node?._previewTarget ?? card.CurrentTarget;

        if (Target != null)
        {
            decimal damage = card.DynamicVars.CalculatedDamage.PreviewValue;
            if (damage.CompareTo(new decimal(Target.MaxHp)) >= 0) return Lethal;
        }
 
        return card.Owner.PlayerCombatState.ExhaustPile.Cards.Count switch
        {
            0 => null,
            1 => Exausted_1,
            2 => Exausted_1,
            3 => Exausted_1,
            4 => Exausted_1,
            _ => Exausted_5,
        };
    }
}
