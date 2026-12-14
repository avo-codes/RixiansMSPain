using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(DoubleEnergy), "OnPlay")]
public class DoubleEnergySFX
{
    static DoubleEnergySFX()
    {
        RunManager.Instance.RunStarted += DoubleEnergyPlayed;
    }

    static void DoubleEnergyPlayed(object? _)
    {
        WasPlayed = false;
    }

    static bool WasPlayed = false;
    static readonly string file_path = "DoubleEnergy.wav";

    static public void Prefix(CardPlay cardPlay)
    {
        if (MyModConfig.UseSimpleMode) return;
        if (!MyModConfig.EnableCardSound) return;
        if (file_path.Length == 0) return;
        if (!MyModConfig.EnableRepeatSound && WasPlayed) return;
        MainFile.Audio.PlaySfx(file_path, volume: 2);
        WasPlayed = true;
    }

}
