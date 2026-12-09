using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(LobbyBehabiour),nameof(LobbyBehabiour.Started?)]
class LobbyBehabiourPatch
{
    static void Prefix(LobbyBehabiour __instance)
    {
        
    }
}
