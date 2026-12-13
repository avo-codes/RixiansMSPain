using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class BullyArt : AlternateCardArt<Bully>
{
    private static CardImg BullyDry { get; } = new("ironclad/bully_dry");

    public override CardImg? Get(Bully card)
    {
        if (card == null || card.CombatState == null || card.IsInCardRewardScreen) return null;

        var node = card.Node;
        // Only really need node?._previewTarget
        var Target = node?._previewTarget ?? card.CurrentTarget;
        if (Target == null) return null;

        bool hasVulnerable = false;
        
        foreach (PowerModel p in Target.Powers)
        {
            if (p is VulnerablePower) hasVulnerable = true;
        }
        
        if (!hasVulnerable) return BullyDry;

        return null;
    }
}