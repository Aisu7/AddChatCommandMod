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

using System.Collections;
using HarmonyLib;
using Hazel.Dtls;
using InnerNet;
using UnityEngine;


namespace AddChatCommandMod;