using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.Start))]
class ShipStatusPatch
{
    static void Postfix(ShipStatus __instance)
    {
       if ()


         
    }
}
