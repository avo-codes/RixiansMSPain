using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Monsters;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;

namespace HideDetailsMod.HideDetailsModCode.AlternateArts.Cards.Ironclad;

public class DominateArt : AlternateCardArt<Dominate>
{
    private static CardImg AeonDom { get; } = new("ironclad/dominate_aeonglass");
    private static CardImg EffigyDom { get; } = new("ironclad/dominate_bygone_effigy");
    private static CardImg ByrdonisDom { get; } = new("ironclad/dominate_byrdonis");
    private static CardImg CeremonialDom { get; } = new("ironclad/dominate_ceremonial_beast");
    private static CardImg CrabDom { get; } = new("ironclad/dominate_crab");
    private static CardImg DeciDom { get; } = new("ironclad/dominate_decimillipede");
    private static CardImg EntomancerDom { get; } = new("ironclad/dominate_entomancer");
    private static CardImg FlailDom { get; } = new("ironclad/dominate_flail_knight");
    private static CardImg PrismDom { get; } = new("ironclad/dominate_infested_prism");
    private static CardImg SandwormDom { get; } = new("ironclad/dominate_insatiable");
    private static CardImg KnowledgeDom { get; } = new("ironclad/dominate_knowledge_demon");
    private static CardImg MatriarchDom { get; } = new("ironclad/dominate_lagavulin");
    private static CardImg MagiDom { get; } = new("ironclad/dominate_magi_knight");
    private static CardImg MechaDom { get; } = new("ironclad/dominate_mecha_knight");
    private static CardImg GardenDom { get; } = new("ironclad/dominate_phantasmal_gardener");
    private static CardImg PhrogDom { get; } = new("ironclad/dominate_phrog_parasite");
    private static CardImg QueenDom { get; } = new("ironclad/dominate_queen");
    private static CardImg RegentDom { get; } = new("ironclad/dominate_regent");
    private static CardImg SkulkingDom { get; } = new("ironclad/dominate_skulking_colony");
    private static CardImg FyshDom { get; } = new("ironclad/dominate_soul_fysh");
    private static CardImg NexusDom { get; } = new("ironclad/dominate_soul_nexus");
    private static CardImg SpectralDom { get; } = new("ironclad/dominate_spectral_knight");
    private static CardImg EelDom { get; } = new("ironclad/dominate_terror_eel");
    private static CardImg TestDom { get; } = new("ironclad/dominate_test_subject");
    private static CardImg KinDom { get; } = new("ironclad/dominate_the_kin");
    private static CardImg VantomDom { get; } = new("ironclad/dominate_vantom");
    private static CardImg WaterfallDom { get; } = new("ironclad/dominate_waterfall_giant");

    public override CardImg? Get(Dominate card)
    {
        if (card == null || card.Node == null) return null;

        var Target = card.Node?._previewTarget ?? card.CurrentTarget;

        if (Target != null)
        {
            if (Target.Monster is Aeonglass) return AeonDom;
            if (Target.Monster is BygoneEffigy) return EffigyDom;
            if (Target.Monster is Byrdonis) return ByrdonisDom;
            if (Target.Monster is CeremonialBeast) return CeremonialDom;
            if (Target.Monster is Crusher) return CrabDom;
            if (Target.Monster is Rocket) return CrabDom;
            if (Target.Monster is DecimillipedeSegment) return DeciDom;
            if (Target.Monster is Entomancer) return EntomancerDom;
            if (Target.Monster is FlailKnight) return FlailDom;
            if (Target.Monster is InfestedPrism) return PrismDom;
            if (Target.Monster is TheInsatiable) return SandwormDom;
            if (Target.Monster is KnowledgeDemon) return KnowledgeDom;
            if (Target.Monster is LagavulinMatriarch) return MatriarchDom;
            if (Target.Monster is MagiKnight) return MagiDom;
            if (Target.Monster is MechaKnight) return MechaDom;
            if (Target.Monster is PhantasmalGardener) return GardenDom;
            if (Target.Monster is PhrogParasite) return PhrogDom;
            if (Target.Monster is Wriggler) return PhrogDom;
            if (Target.Monster is Queen) return QueenDom;
            if (Target.Monster is SkulkingColony) return SkulkingDom;
            if (Target.Monster is SoulFysh) return FyshDom;
            if (Target.Monster is SoulNexus) return NexusDom;
            if (Target.Monster is SpectralKnight) return SpectralDom;
            if (Target.Monster is TerrorEel) return EelDom;
            if (Target.Monster is TestSubject) return TestDom;
            if (Target.Monster is KinPriest) return KinDom;
            if (Target.Monster is KinFollower) return KinDom;
            if (Target.Monster is Vantom) return VantomDom;
            if (Target.Monster is WaterfallGiant) return WaterfallDom;
        }
        
        return UsesDominateArt[card] ? RegentDom : null;
    }

    static SavedSpireField<Dominate, bool> UsesDominateArt { get; } = new(() => false, "MSPain_IsRegentDom");

    [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.BeforeHandDrawLate))]
    static class DominateArtPatch
    {
        [HarmonyPrefix]
        static void BeforeHandDrawLate(AbstractModel __instance)
        {
            if (__instance is not Dominate card) return;
            Rng rng = Rng.Chaotic;
            uint v = rng.NextUnsignedInt(10);
            var shouldUseRegent = v == 0;
            UsesDominateArt[card] = shouldUseRegent;
            if (card.DeckVersion is Dominate DeckVersion) UsesDominateArt[DeckVersion] = shouldUseRegent;
        }
    }
}