using System;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class OfferingArt : AlternateCardArt<Offering>
{
    private static CardImg Earrings { get; } = new("ironclad/offering_earrings");

    public override CardImg? Get(Offering card)
    {
        if (card == null || card.CombatState == null) return null;

        foreach (Player player in card.CombatState.Players)
        {
            if (player.GetRelic<WhisperingEarring>() != null) return Earrings;
        }

        return null;
    }
}
