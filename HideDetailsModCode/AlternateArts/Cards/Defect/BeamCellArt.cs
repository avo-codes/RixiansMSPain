using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Defect;

public class BeamCellArt : AlternateCardArt<BeamCell>
{
    static CardImg Beam { get; } = new("defect/beam_cell_beam");

    public override CardImg? Get(BeamCell card)
    {
        if (UsesBeamArt[card]) return Beam;
        return null;
    }

    static SavedSpireField<BeamCell, bool> UsesBeamArt { get; } = new(() => false, "MSPain_IsBeam");

    [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.BeforeHandDrawLate))]
    static class BeamCellArtPatch
    {
        [HarmonyPrefix]
        static void BeforeHandDrawLate(AbstractModel __instance, Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
        {
            if (__instance is not BeamCell card) return;
            Rng rng = Rng.Chaotic;
            uint v = rng.NextUnsignedInt(10);
            var shouldUseBeam = v == 0;
            UsesBeamArt[card] = shouldUseBeam;
            if (card.DeckVersion is BeamCell DeckVersion) UsesBeamArt[DeckVersion] = shouldUseBeam;
        }
    }
}
