using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Helpers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.Races;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(BossUIinSandbox.Main), BossUIinSandbox.ModHelperData.Name, BossUIinSandbox.ModHelperData.Version, BossUIinSandbox.ModHelperData.Author)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace BossUIinSandbox;

public class Main : BloonsTD6Mod
{
    internal static void StartCoroutine(Il2CppSystem.Collections.IEnumerator coroutine) =>
        MelonCoroutines.Start(new Il2CppEnumerator(coroutine));
}
