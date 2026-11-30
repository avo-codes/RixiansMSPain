using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Combat;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(Chaos), "OnPlay")]
class ChaosVoiceover
{
    // HideDetailsMod/audio/{filename}
    // .wav or .ogg only
    static string[] Assets => [
        "Chaos.wav",
        "Chaos_plus.wav",
        "ChaosMetamorphosis.wav"
    ];
    static public void Prefix(CardPlay cardPlay)
    {
        if (MyModConfig.UseSimpleMode) return;
        if (!MyModConfig.EnableCardSound) return;
        if (Assets.Length == 0) return;
        if (!MyModConfig.EnableRepeatSound && CombatManager.Instance.History.CardPlaysFinished.Any(entry => entry.Actor == cardPlay.Player.Creature && entry.CardPlay.Card is Chaos)) return; 
        var MetamorphosisPlayedThisCombat =
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry => entry.Actor == cardPlay.Player.Creature && entry.CardPlay.Card is Metamorphosis);
       
        var chosen = Assets[0];
        if (cardPlay.Card.IsUpgraded) chosen = Assets[1];
        if (MetamorphosisPlayedThisCombat) chosen = Assets[2];

        MainFile.Audio.PlaySfx(chosen, volume: 2);
    }
}