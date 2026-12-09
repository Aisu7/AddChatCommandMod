using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(LobbyBehabiour),nameof(LobbyBehabiour.Started?)]
class LobbyBehabiourPatch
{
    static void Prefix(LobbyBehabiour __instance)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;
        
    }
}
