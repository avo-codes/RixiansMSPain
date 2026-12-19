using System;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class InflameArt : AlternateCardArt<Inflame>
{
    private static CardImg Wilson { get; } = new("ironclad/inflame_wilson");

    public override CardImg? Get(Inflame card)
    {
        if (card.Owner.RunState.CurrentRoom is RestSiteRoom)
        {
            return Wilson;
        }

        return null;
    }

}
