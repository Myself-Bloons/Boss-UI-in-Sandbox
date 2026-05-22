global using BTD_Mod_Helper;
global using BTD_Mod_Helper.Extensions;
global using HarmonyLib;
global using Il2CppAssets.Scripts.Data;
global using Il2CppAssets.Scripts.Data.Boss;
global using Il2CppAssets.Scripts.Data.Legends;
global using Il2CppAssets.Scripts.Models;
global using Il2CppAssets.Scripts.Models.Bloons;
global using Il2CppAssets.Scripts.Simulation.Bloons;
global using Il2CppAssets.Scripts.Unity;
global using Il2CppAssets.Scripts.Unity.Bridge;
global using Il2CppAssets.Scripts.Unity.UI_New.InGame;
global using Il2CppAssets.Scripts.Unity.UI_New.InGame.BloonMenu;
global using Il2CppAssets.Scripts.Unity.UI_New.InGame.Races;
global using MelonLoader;
global using UnityEngine;

[assembly: MelonInfo(typeof(BossUIinSandbox.Main), BossUIinSandbox.ModHelperData.Name, BossUIinSandbox.ModHelperData.Version, BossUIinSandbox.ModHelperData.Author)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace BossUIinSandbox;

public class Main : BloonsTD6Mod
{
    public override void OnNewGameModel(GameModel gameModel)
    {
        foreach (var bloon in gameModel.bloons)
        {
            if (bloon.isBossSegment) continue;
            if (bloon.isCamo || bloon.isGrow || bloon.isFortified) continue;
            bloon.dontShowInSandbox = false;
            bloon.dontShowInSandboxOnRelease = false;
            bloon.legendsType = LegendsType.None;
        }
    }

    public override void OnMatchStart()
    {
        if (!InGame.instance.bridge.IsSandboxMode()) return;

        InGame.instance.InstantiateUiObject("BossUI", new System.Action<GameObject>(o =>
        {
            o.GetComponent<BossUI>().Initialise().StartCoroutine();
        })).StartCoroutine();
    }

    public override void OnBloonCreated(Bloon bloon)
    {
        if (!InGame.instance.bridge.IsSandboxMode() || !bloon.bloonModel.isBoss) return;

        var clip = GameData.Instance.bosses.GetBossData(GetBossType(bloon.bloonModel.baseId))?.musicTrack?.Clip;
        if (clip == null) return;

        var audio = Game.instance.audioFactory;
        audio.StopMusic();
        audio.PlayMusic(clip);
        audio.musicFactory.bossMusicClip = clip;
        audio.musicFactory.BossMusicIsPlaying = true;
    }

    private static BossType GetBossType(string baseId) => baseId switch
    {
        _ when baseId.StartsWith(nameof(BossType.Lych)) => BossType.Lych,
        _ when baseId.StartsWith(nameof(BossType.Vortex)) => BossType.Vortex,
        _ when baseId.StartsWith(nameof(BossType.Dreadbloon)) => BossType.Dreadbloon,
        _ when baseId.StartsWith(nameof(BossType.Phayze)) => BossType.Phayze,
        _ when baseId.StartsWith(nameof(BossType.Blastapopoulos)) => BossType.Blastapopoulos,
        _ when baseId.StartsWith(nameof(BossType.Diamondback)) => BossType.Diamondback,
        _ => BossType.Bloonarius
    };
}
