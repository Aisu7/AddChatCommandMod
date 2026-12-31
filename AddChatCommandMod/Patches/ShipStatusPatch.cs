using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.Start))]
class ShipStatusPatch
{
    static void Postfix(ShipStatus __instance)
    {
       if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;

        InGameLogo.ShowLogo(__instance);


        //プレイヤー取得はロビーの方のパッチにする。         
    }
}

[HarmonyPatch(typeof(HudManager),nameof(HudManager.Start))]
class a
{
    static void Postfix(HudManager __instance)
    {
       if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;

        LobbyLogo.ShowLogo(__instance);

        //プレイヤー取得はロビーの方のパッチにする。       
    }
}

