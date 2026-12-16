using HarmonyLib;
using InnerNet;
using UnityEngine;
using BepInEx.Unity.IL2CPP.Utils.Collections;

namespace AddChatCommandMod;

// CreatePlayer自体はコールチンメゾットである
// OnJoinPlayer(プレイヤーの参加リクエスト) -> CreatePlayer(リクエストを受けてChatacterを作る。入室拒否もここで判断。処理は別)
[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.CreatePlayer))]
class CreatePlayerPatch
{
    // 使いやすいようにリストを追加していくのもありですね。

    // コールチンメゾットであるが、Postfixはコールチンの完了を待たずに開始される。
    static void Postfix(ClientData __0)
    {
        AddChatCommandModLog.LogInfo("Postfix開始");

        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Joined)
            return;

        if (!AmongUsClient.Instance.AmHost)
            return;
            
        HudManager.Instance.StartCoroutine(GetPlayerId(__0).WrapToIl2Cpp());
    }

    static System.Collections.IEnumerator GetPlayerId(ClientData __0)
    {
        AddChatCommandModLog.LogInfo("GetPlayerId開始");
        float waittime = 10f;
        while (waittime > 0f)
        {
            // __0.Characterが作られてないだけで、__0は退出以外nullになることがほとんどない
            if (__0 == null || __0.InScene == false)
            {
                AddChatCommandModLog.LogInfo("待機中断: クライアントが切断されました");
                yield break;
            }

            if (__0.Character != null && 
                __0.Character.Data != null && 
                __0.Character.Data.PlayerId != byte.MaxValue)
            {
                break;
            }

            waittime -= Time.deltaTime;
            yield return null;
        }
        
        AddChatCommandModLog.LogInfo($"待機終了 Character: {__0.Character != null}, InScene: {__0.InScene}");

        if (__0 == null || __0.Character == null || __0.Character.Data == null || __0.InScene == false || __0.Character.Data.PlayerId == byte.MaxValue)
            yield break;

        if (!ChatCommandHelper.InGamePlayer.ContainsValue(__0.Character))
        {
            ChatCommandHelper.InGamePlayer[__0.Character.Data.PlayerId] = __0.Character;
            AddChatCommandModLog.LogInfo("辞書登録完了");
        }
        else
            AddChatCommandModLog.LogInfo("登録済みのキャラクター");

        yield return new WaitForSeconds(0.5f);

        if (__0.Character != null && __0.InScene)
        {
            VanillaRpc.Chat.SendPrivateChat(__0.Character, ModTranslations.GetString("WELCOMEMESSAGE0"));
            AddChatCommandModLog.LogInfo("ウェルカムメッセージ送信");
        }

    }
}


[HarmonyPatch(typeof(AmongUsClient),nameof(AmongUsClient.OnPlayerLeft))]
class RemovePlayerPatch
{
    // Prefixにしないとデータ取得ができない可能性はあるのかな
    static void Prefix(ClientData __0)
    {
        if (AmongUsClient.Instance.GameState == InnerNetClient.GameStates.NotJoined)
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
            ChatCommandHelper.InGamePlayer.Remove(__0.Character.Data.PlayerId);
        }
    }
}