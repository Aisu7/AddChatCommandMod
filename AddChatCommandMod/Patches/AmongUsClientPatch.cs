using System.Collections;
using HarmonyLib;
using InnerNet;
using UnityEngine;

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
        

        if (!ChatCommandHelper.InGamePlayer.ContainsValue(clientData.Character))
        {
            ChatCommandHelper.InGamePlayer.Add(clientData.Character.Data.PlayerName,clientData.Character);
        }
    }
}

[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.RemovePlayer))]
class RemovePlayerPatch
{
    static void Postfix(ClientData __0)
    {
        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;
            

        if (__0.Character == null)
        {
            //
            return;
        }

        if (ChatCommandHelper.InGamePlayer.ContainsValue(__0.Character))
        {
            ChatCommandHelper.InGamePlayer.Remove(__0.Character.Data.PlayerName);
        }
    }
}