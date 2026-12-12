/*using HarmonyLib;
using System.Collections;

namespace AddChatCommandMod;

// 1回めの起動
[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Awake))]
static class AwakenPatch
{
    
    static void Postfix(MainMenuManager __instance)
    {
        var Logo = Main.TryGetBytes(//ロゴのpngの名前);
            MemoryStream(Logo);

            
    }
}
[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
static class StartPatch
{
    static void Postfix(MainMenuManager __instance)
    {       
        if (?? == null || ?? == ??)
            return;
    }
}*/
