using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(CalculatedGamble), "OnPlay")]
class CalculatedGambleVoiceover
{
    static CalculatedGambleVoiceover()
    {
        RunManager.Instance.RunStarted += GamblePlayed;
    }

    static void GamblePlayed(object? _)
    {
        WasPlayed = false;
    }



    static bool WasPlayed = false;

    // HideDetailsMod/audio/{filename}
    // .wav or .ogg only
    static string[] Assets => [
        "GambleAllIn.wav",
        "GambleFiddle.wav"
    ];
    static public void Prefix(CardPlay cardPlay)
    {
        if (MyModConfig.UseSimpleMode) return;
        if (!MyModConfig.EnableCardSound) return;
        if (Assets.Length == 0) return;
        if (!MyModConfig.EnableRepeatSound && WasPlayed) return;
        var chosen = cardPlay.Player.Relics.OfType<Fiddle>().Any() ? Assets.ElementAt(1) : Assets.First();
        MainFile.Audio.PlaySfx(chosen, volume: 2);
        WasPlayed = true;
    }
}
