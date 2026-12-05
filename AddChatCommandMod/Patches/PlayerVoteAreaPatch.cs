using HarmonyLib;
using BepInEx;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(PlayerVoteArea),nameof(PlayerVoteArea.Select))]
class SelectPatch
{
    static void Postfix(PlayerVoteArea  __instance)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined && AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return;
        if (!AmongUsClient.Instance.AmHost)
            return;

        if (UnityInput.Current.GetKey(UnityEngine.KeyCode.LeftControl) || UnityInput.Current.GetKey(UnityEngine.KeyCode.RightControl))
        {
            TogglePatch.SetSelectedPlayerName(GameData.Instance.GetPlayerById(__instance.PlayerId).PlayerName);
            Logger.AddChatCommandModLog(Logger.Log.LogInfo,"PlayerVoteArea Postfix　ifの処理完了起動");
        }
    }
}
