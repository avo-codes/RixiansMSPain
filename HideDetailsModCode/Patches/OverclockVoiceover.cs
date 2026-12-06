using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(Overclock), "OnPlay")]
class OverclockVoiceover
{
    static OverclockVoiceover()
    {
        RunManager.Instance.RunStarted += OverclockPlayed;
    }

    static void OverclockPlayed(object? _)
    {
        WasPlayed = false;
    }

    static bool WasPlayed = false;

    // HideDetailsMod/audio/{filename}
    // .wav or .ogg only
    static string[] Assets => [
        "OverclockTwo.wav",
        "OverclockThree.wav"
    ];
    static public void Prefix(CardPlay cardPlay)
    {
        if (MyModConfig.UseSimpleMode) return;
        if (!MyModConfig.EnableCardSound) return;
        if (Assets.Length == 0) return;
        if (!MyModConfig.EnableRepeatSound && WasPlayed) return;
        var chosen = cardPlay.Card.IsUpgraded == true ? Assets.ElementAt(1) : Assets.First();
        MainFile.Audio.PlaySfx(chosen, volume: 2);
        WasPlayed = true;
    }
}