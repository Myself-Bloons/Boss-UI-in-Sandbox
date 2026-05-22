namespace BossUIinSandbox;

[HarmonyPatch(typeof(UnityToSimulation), nameof(UnityToSimulation.GetBossBloon))]
internal static class UnityToSimulation_GetBossBloon
{
    [HarmonyPostfix]
    internal static void Postfix(UnityToSimulation __instance, ref Bloon? __result)
    {
        if (__instance.IsSandboxMode()) __result ??= __instance.GetBossBloonTTS()?.GetSimBloon();
    }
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
