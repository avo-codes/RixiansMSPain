using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace HideDetailsMod.HideDetailsModCode.Patches;

[HarmonyPatch(typeof(NPower), nameof(NPower._Ready))]
public class MachineLearningIconReplacer
{

static readonly string ML_Path = "res://HideDetailsMod/images/atlases/card_atlas.sprites/power/machine_learning_power.tres";
static readonly string ML_Big_Path = "res://HideDetailsMod/artist_assets/power/machine_learning_power.png";
    
    public static void Postfix(PowerModel ____model, TextureRect ____icon)
    {
        if (____model == null) return;
        if (!____model.PackedIconPath.Contains("machine_learning_power")) return;
        ____icon.Texture = ResourceLoader.Load<Texture2D>(ML_Path, null, ResourceLoader.CacheMode.Reuse);
    }
}
