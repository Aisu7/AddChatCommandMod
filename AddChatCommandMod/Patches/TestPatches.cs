/*using HarmonyLib;
using BepInEx;
using System.IO;
using Il2CppSystem.Configuration; 


namespace AddChatCommandMod;

[HarmonyPatch(typeof(PlayerVoteArea),nameof(PlayerVoteArea.Select))]
public class TestClass
{
    public static void Postfix(PlayerVoteArea  __instance)
    {
        if (UnityInput.Current.GetKey(UnityEngine.KeyCode.LeftControl) || UnityInput.Current.GetKey(UnityEngine.KeyCode.RightControl))
        {
            FieldSetterPatch.SetSelectedPlayerName(GameData.Instance.GetPlayerById(__instance.PlayerId).PlayerName);
            AddChatCommandModLog.LogInfo("PlayerVoteArea Postfix　ifの処理完了起動");
        }
    }
}*/

/*using System.Collections;
using HarmonyLib;
using Hazel.Dtls;
using InnerNet;
using UnityEngine;


namespace AddChatCommandMod;
// InnerNet.GameListing.大事。
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CreatePlayer))]
public class TestClass
{
    public static readonly List<PlayerControl> InGamePlayer = new();
    // 使いやすいようにリストを追加していくのもありですね。

    static void Postfix(ClientData __0)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;

        AmongUsClient.Instance.StartCoroutine(nameof(GetPlayerId),__0);
    }

    static IEnumerator GetPlayerId(ClientData clientData)
    {
        float timeout = 10f;
        while (clientData.Character == null== true && timeout <= 0f)
        {
            timeout -= Time.deltaTime;
            yield return null;
        }

        if (clientData.Character == null)
            yield break;
        
        var player = clientData.Character;

        if (!InGamePlayer.Contains(player))
        {
            InGamePlayer.Add(player);
        }
        InGamePlayer.Add(player);
    }
}*/



/*
using AmongUs.Data.Settings;
using HarmonyLib;
using Hazel;
using InnerNet;
using Rewired.Data;
using UnityEngine;


namespace AddChatCommandMod;

[HarmonyPatch(typeof(ShipStatus),nameof(ShipStatus.RpcUpdateSystem))]
class RpcUpdateSystemPatch
{
    //仮
    public static bool IsSabotageEnabled = true;
    static bool Prefix(SystemTypes __0, MessageWriter __1)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return true;

        if (!AmongUsClient.Instance.AmHost)
            return true;

        if (__0 == SystemTypes.Comms || 
            __0 == SystemTypes.Electrical || 
            __0 == SystemTypes.HeliSabotage || 
            __0 == SystemTypes.LifeSupp || 
            __0 == SystemTypes.MushroomMixupSabotage ||
            __0 == SystemTypes.Reactor)
        {
            AddChatCommandModLog.LogInfo(__1);
            return IsSabotageEnabled;  // ? true : false;
        }
        return true;
    }


    static void Postfix(ShipStatus __instance, SystemTypes __0, MessageWriter __1)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;

        if (IsSabotageEnabled)
            return;

        if(__instance.Systems.TryGetValue(__0, out ISystemType? value))
        {
            if (value.Equals(SystemTypes.Comms) || 
                value.Equals(SystemTypes.Electrical) || 
                value.Equals(SystemTypes.HeliSabotage) || 
                value.Equals(SystemTypes.LifeSupp) || 
                value.Equals(SystemTypes.MushroomMixupSabotage) ||
                value.Equals(SystemTypes.Reactor))
            {
                __instance.RepairCriticalSabotages();
            }
        }
        else
        {
            AddChatCommandModLog.LogMessage("Systems.TryGetValue()の結果がnull");
        }
    }
}

[HarmonyPatch(typeof(MapBehaviour),nameof(MapBehaviour.ShowSabotageMap))]
class ShowSabotageMapPatch
{
    //仮
    static bool Prefix(MapBehaviour __instance)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return true;

        if (!AmongUsClient.Instance.AmHost)
            return true;

        if (RpcUpdateSystemPatch.IsSabotageEnabled == true)
        {
            __instance.ShowNormalMap();
            return false;
        }
        return true;
    }
}

[HarmonyPatch(typeof(SabotageSystemType),nameof(SabotageSystemType.SetInitialSabotageCooldown))]
class SetInitialSabotageCooldownPatch
{
    //仮
    static void Postfix(SabotageSystemType __instance)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;

        if (RpcUpdateSystemPatch.IsSabotageEnabled == true)
        {
            SabotageSystemType.SpecialSabDelay = float.MaxValue;
        }
    }
}
*/

