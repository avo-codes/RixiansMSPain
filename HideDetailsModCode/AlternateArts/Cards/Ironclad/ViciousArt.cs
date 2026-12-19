using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class ViciousArt : AlternateCardArt<Vicious>
{
    internal static CardImg? Page2 { get; } = new("ironclad/vicious_2");
    internal static CardImg? Page3 { get; } = new("ironclad/vicious_3");
    internal static CardImg? Page4 { get; } = new("ironclad/vicious_4");
    internal static CardImg? Page5 { get; } = new("ironclad/vicious_5");
    internal static CardImg? Page6 { get; } = new("ironclad/vicious_6");

    private int Page = 0;

    public override CardImg? Get(Vicious card)
    {
        return Page switch
        {
            0 => null,
            1 => Page2,
            2 => Page3,
            3 => Page4,
            4 => Page5,
            5 => Page6,
            _ => null

        };
    }

    public override void AfterNCardUpdateVisuals(Vicious card, NCard node, PileType pileType, CardPreviewMode previewMode)
    {
        Page = (Page + 1) % 6;
    }

}
