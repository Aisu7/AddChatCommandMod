using HarmonyLib;
using InnerNet;
using UnityEngine;
using BepInEx.Unity.IL2CPP.Utils.Collections;

namespace AddChatCommandMod;

// InnerNet.GameListing.大事。
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CreatePlayer))]
class CreatePlayerPatch
{
    // 使いやすいようにリストを追加していくのもありですね。

    static void Postfix(ClientData __0)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;
            
        HudManager.Instance.StartCoroutine(GetPlayerId(__0).WrapToIl2Cpp());
    }

    static System.Collections.IEnumerator GetPlayerId(ClientData clientData)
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

        if (!ChatCommandHelper.InGamePlayer.ContainsValue(player))
        {
            ChatCommandHelper.InGamePlayer.Add(player.name,player);
        }
    }
}

[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.RemovePlayer))]
class RemovePlayerPatch
{
}
