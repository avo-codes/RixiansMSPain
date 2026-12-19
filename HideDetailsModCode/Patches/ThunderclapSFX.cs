using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(Thunderclap), "OnPlay")]
public class ThunderclapSFX
{
    static ThunderclapSFX()
    {
        RunManager.Instance.RunStarted += ThunderclapPlayed;
    }

    static void ThunderclapPlayed(object? _)
    {
        WasPlayed = false;
    }

    static readonly string Asset = "Thunderclap.wav";
    static bool WasPlayed = false;

    static public void Prefix(CardPlay cardPlay)
    {
        if (MyModConfig.UseSimpleMode) return;
        if (!MyModConfig.EnableCardSound) return;
        if (!MyModConfig.EnableRepeatSound && WasPlayed) return; 

        MainFile.Audio.PlaySfx(Asset, volume: 2);
        WasPlayed = true;
    }

}
