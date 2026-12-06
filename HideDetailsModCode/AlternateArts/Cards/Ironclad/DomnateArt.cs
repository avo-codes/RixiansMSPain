using HideDetailsMod.HideDetailsModCode;
using HideDetailsMod.HideDetailsModCode.AlternateArts;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class DominateArt : AlternateCardArt<Dominate>
{
    private static CardImg FlailKniteDom { get; } = new("ironclad/dominate_flail");
    private static CardImg VantomDom { get; } = new("ironclad/dominate_vantom");

    public override CardImg? Get(Dominate card)
    {
        if (card == null || card.CombatState == null || card.CombatState.Enemies == null) return null;

        var enemies = card.CombatState.Enemies;

        foreach (var enemy in enemies)
        {
            if (enemy.Monster is FlailKnight) return FlailKniteDom;
            if (enemy.Monster is Vantom) return VantomDom;
        }
        return null;
    }
}