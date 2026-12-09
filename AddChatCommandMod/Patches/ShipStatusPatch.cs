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

        //プレイヤー取得はロビーの方のパッチにする。

        

        
         
    }
}
