using MegaCrit.Sts2.Core.Models.Cards;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class PactsEndArt : AlternateCardArt<PactsEnd>
{
    private static CardImg WhenReady { get; } = new("ironclad/pacts_end_ready");

    public override CardImg? Get(PactsEnd card)
    {
        if (card == null || card.IsInCardRewardScreen ||
        card.Owner == null || card.Owner.PlayerCombatState == null ||
        card.Owner.PlayerCombatState.ExhaustPile == null) return null;

        return card.Owner.PlayerCombatState.ExhaustPile.Cards.Count >= 3 ? WhenReady : null;
    }

}
