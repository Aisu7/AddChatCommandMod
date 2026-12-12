using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(LobbyBehaviour),nameof(LobbyBehaviour.Start))]
class LobbyBehabiourPatch
{
    static void Prefix(LobbyBehaviour __instance)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;
        
    }
}
