using System.Collections;
using HarmonyLib;
using InnerNet;

namespace AddChatCommandMod;
// InnerNet.GameListing.大事。
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CreatePlayer))]
class CreatePlayerPatch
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
}
