using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

// withの文字の追加をしたい
// Logファイルを新規作成
[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
class StartPatch
{
    static void Postfix(MainMenuManager __instance)
    {
        MainMenuLogo.ShowLogo(__instance);
    }
}