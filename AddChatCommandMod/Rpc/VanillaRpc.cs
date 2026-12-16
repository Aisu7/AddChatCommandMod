using Hazel;
using InnerNet;
using UnityEngine;

namespace AddChatCommandMod;

static class VanillaRpc
{
    private static PlayerControl SelectChatSender()
    {
        if (!PlayerControl.LocalPlayer.Data.IsDead)
        {
            return PlayerControl.LocalPlayer;
        }
        else
        {
            PlayerControl? player;
            player = PlayerControl.AllPlayerControls.ToArray().Where(x => x != null && x.Data != null && !x.Data.IsDead).OrderBy(x => x.PlayerId).FirstOrDefault();
            if (player == null)
            {
                AddChatCommandModLog.LogInfo("SelectChatSenderで生存playerが0のため、ホストが送信をします。");
                return PlayerControl.LocalPlayer;
            }

            return player;
        }
    }

// ==ChatClass==
    public static class Chat
    {
        public static void SendLocalChat(string message)
        {
            MessageWriter writer = 
                AmongUsClient.Instance.StartRpcImmediately(
                PlayerControl.LocalPlayer.NetId,
                (byte)RpcCalls.SendChat,
                SendOption.Reliable,
                AmongUsClient.Instance.ClientId);
            writer.Write(message);
            
            AmongUsClient.Instance.FinishRpcImmediately(writer);
        }


        public static void SendPrivateChat(PlayerControl readerPlayer, string message)
        {
            SendPrivateChat(new[] {readerPlayer}, message);
        }
        public static void SendPrivateChat(PlayerControl[] readerPlayers, string message)
        {
            var player = SelectChatSender();

            foreach(var readerPlayer in readerPlayers)
            {
                MessageWriter writer =
                    AmongUsClient.Instance.StartRpcImmediately(
                    player.NetId,
                    (byte)RpcCalls.SendChat,
                    SendOption.Reliable,
                    readerPlayer.OwnerId);
                writer.Write(message);
                
                AmongUsClient.Instance.FinishRpcImmediately(writer);
            }
        }


        // 通常通りにチャットが送信できる
        public static void SendNormalChat(PlayerControl sourcePlayer, string message)
        {
            Chat.SendNormalChat(new[] {sourcePlayer}, message);
        }
        public static void SendNormalChat(PlayerControl[] sourcePlayers, string message)
        {
            foreach(var sourcePlayer in sourcePlayers)
            {
                MessageWriter writer =
                    AmongUsClient.Instance.StartRpcImmediately(
                    sourcePlayer.NetId,
                    (byte)RpcCalls.SendChat,
                    SendOption.Reliable,
                    -1);
                writer.Write(message);

                AmongUsClient.Instance.FinishRpcImmediately(writer);
            }
        }

        public static void SendAllClientsChat(string message)
        {
            var player = SelectChatSender();
            MessageWriter writer =
                AmongUsClient.Instance.StartRpcImmediately(
                player.NetId,
                (byte)RpcCalls.SendChat,
                SendOption.Reliable,
                -1);
            writer.Write(message);

            AmongUsClient.Instance.FinishRpcImmediately(writer);
        }
    }
    


// ==PlayerClass==
    public class Player
    {
        public static void MurderPlayer(PlayerControl targetPlayers)
        {
            MurderPlayer(new[] {targetPlayers});
        }
        public static void MurderPlayer(PlayerControl[] targetPlayers)
        {
            var player = SelectChatSender();
            foreach (var targetPlayer in targetPlayers)
            {
                if (targetPlayer.Data.IsDead)
                {
                    //意図あまりしていない動作なのでログ出す。
                    // !kill のほうは、GetPlayerByPlayerNameのOnlyIsAliveをtrueにしているため、意図していない動作
                    AddChatCommandModLog.LogError($"MurderPlayerで死亡済みプレイヤーが選択されました。continueします。");
                    continue;
                }
                else
                {
                    int attemptCount = 0;
                    while (!targetPlayer.Data.IsDead)
                    {
                        player.RpcMurderPlayer(targetPlayer,true);
                        attemptCount++;
                        if (targetPlayer.Data.IsDead == true)
                        {
                            VanillaRpc.Chat.SendLocalChat($"{targetPlayer.Data.PlayerName}をキルしました。");
                            AddChatCommandModLog.LogInfo($"MurderPlayerで{targetPlayer.Data.PlayerName}を正常にキルしました。");
                        }

                        if (attemptCount >= 20)
                        {
                            //チャットに送信
                            break;
                        }
                    }
                }
            }
        }


        public static void TeleportPlayer(PlayerControl fromPlayer, PlayerControl toPlayer)
        {
            TeleportPlayer(new[] {fromPlayer},toPlayer);
        }
        public static void TeleportPlayer(PlayerControl[] fromPlayers, PlayerControl toPlayer)
        {
            Vector2 vector2 = toPlayer.transform.position;
            
            foreach (var fromPlayer in fromPlayers)
            {
                //fromPlayer・・・移動するプレイヤー
                //toPlayer・・・移動先となるプレイヤー
                MessageWriter writer =
                    AmongUsClient.Instance.StartRpcImmediately(
                    fromPlayer.NetId,
                    (byte)RpcCalls.SnapTo,
                    SendOption.Reliable,
                    toPlayer.OwnerId);     
                NetHelpers.WriteVector2(vector2,writer);
                writer.Write((ushort)(fromPlayer.NetTransform.lastSequenceId + 2));

                AmongUsClient.Instance.FinishRpcImmediately(writer);        
            }
            
        }
    }
}
