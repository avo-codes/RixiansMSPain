using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class AngerArt : AlternateCardArt<Anger>
{
    private static CardImg Anger1 { get; } = new("ironclad/anger_1");
    private static CardImg Anger2 { get; } = new("ironclad/anger_2");
    private static CardImg Anger3 { get; } = new("ironclad/anger_3");
    private static CardImg Anger4 { get; } = new("ironclad/anger_4");
    private static CardImg Anger5 { get; } = new("ironclad/anger_5");
    
    public override CardImg? Get(Anger card)
    {
        if (card == null || card.Owner == null || card.Owner.PlayerCombatState == null || card.IsInCardRewardScreen) return null;

        var numAnger = 0;

        foreach (CardModel c in card.Owner.PlayerCombatState.Hand.Cards)
            if (c is Anger) numAnger++;

        return numAnger switch
        {
            0 => null,
            1 => null,
            2 => Anger1,
            3 => Anger2,
            4 => Anger3,
            5 => Anger4,
            _ => Anger5,
        };
    }
}