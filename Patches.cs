using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using HarmonyLib;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Data.Boss;
using Il2CppAssets.Scripts.Models.Bloons;
using Il2CppAssets.Scripts.Simulation.Bloons;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Bridge;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.BloonMenu;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.Races;
using UnityEngine;

namespace BossUIinSandbox;

[HarmonyPatch(typeof(InGame), nameof(InGame.StartMatch))]
internal static class InGame_StartMatch
{
    [HarmonyPostfix]
    internal static void Postfix(InGame __instance)
    {
        if (!__instance.bridge.IsSandboxMode()) return;

        Main.StartCoroutine(__instance.InstantiateUiObject("BossUI", new System.Action<GameObject>(o =>
        {
            Main.StartCoroutine(o.GetComponent<BossUI>().Initialise());
        })));
    }
}

[HarmonyPatch(typeof(UnityToSimulation), nameof(UnityToSimulation.GetBossBloon))]
internal static class UnityToSimulation_GetBossBloon
{
    [HarmonyPostfix]
    internal static void Postfix(UnityToSimulation __instance, ref Bloon? __result)
    {
        if (__instance.IsSandboxMode()) __result ??= __instance.GetBossBloonTTS()?.GetSimBloon();
    }
}

[HarmonyPatch(typeof(BloonMenu), nameof(BloonMenu.CreateBloonButtons))]
internal static class BloonMenu_CreateBloonButtons
{
    [HarmonyPrefix]
    internal static void Prefix(Il2CppSystem.Collections.Generic.List<BloonModel> sortedBloons)
    {
        foreach (var bloon in InGame.Bridge.Model.bloons)
        {
            if (ShouldAddToSandbox(bloon) && !sortedBloons.Contains(bloon))
            {
                sortedBloons.Add(bloon);
            }
        }
    }

    private static bool ShouldAddToSandbox(BloonModel bloon)
    {
        if (bloon.isBossSegment) return false;
        if (bloon.HasTag(BloonTag.Boss)) return true;
        if (bloon.baseId.Contains("Golden")) return true;
        if (bloon.baseId.Contains("DreadRock")) return true;
        if (bloon.IsExclusiveToLegends) return true;
        if (bloon.HasBehavior<Il2CppAssets.Scripts.Models.Bloons.Behaviors.DynamiteBloonBehaviorModel>()) return true;
        if (bloon.HasBehavior<Il2CppAssets.Scripts.Models.Bloons.Behaviors.GlassBloonBehaviorModel>()) return true;
        if (bloon.HasBehavior<Il2CppAssets.Scripts.Models.Bloons.Behaviors.RetributionBloonBehaviorModel>()) return true;
        if (bloon.HasBehavior<Il2CppAssets.Scripts.Models.Bloons.Behaviors.RingleaderBloonBehaviorModel>()) return true;

        return false;
    }
}

[HarmonyPatch(typeof(Bloon), nameof(Bloon.OnSpawn))]
internal static class Bloon_OnSpawn
{
    [HarmonyPostfix]
    internal static void Postfix(Bloon __instance)
    {
        if (!InGame.instance.bridge.IsSandboxMode() || !__instance.bloonModel.isBoss) return;

        var clip = GameData.Instance.bosses.GetBossData(GetBossType(__instance.bloonModel.baseId))?.musicTrack?.Clip;
        if (clip == null) return;

        var audio = Game.instance.audioFactory;
        audio.StopMusic();
        audio.PlayMusic(clip);
        audio.musicFactory.bossMusicClip = clip;
        audio.musicFactory.BossMusicIsPlaying = true;
    }

    private static BossType GetBossType(string id) =>
        id.Contains("Lych") ? BossType.Lych :
        id.Contains("Vortex") ? BossType.Vortex :
        id.Contains("Dreadbloon") ? BossType.Dreadbloon :
        id.Contains("Phayze") ? BossType.Phayze :
        id.Contains("Blastapopoulos") ? BossType.Blastapopoulos :
        id.Contains("Diamondback") ? BossType.Diamondback :
        BossType.Bloonarius;
}

[HarmonyPatch(typeof(Bloon), nameof(Bloon.OnDestroy))]
internal static class Bloon_OnDestroy
{
    [HarmonyPostfix]
    internal static void Postfix(Bloon __instance)
    {
        if (!InGame.instance.bridge.IsSandboxMode() || !__instance.bloonModel.isBoss) return;
        if (InGame.instance.bridge.GetBossBloonTTS() != null) return;

        var audio = Game.instance.audioFactory;
        audio.FadeMusic();
        audio.musicFactory.BossMusicIsPlaying = false;
        audio.musicFactory.bossMusicClip = null;
        audio.musicFactory.StartInGameMusic();
    }
}
