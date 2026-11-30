using InnerNet;

namespace AddChatCommandMod;

static class TeleportStore
{
    public static bool IsEnabled = true;
}

class TeleportSend : ISendChatCommand
{
    string IChatCommand.Category => "Teleport";
    string IChatCommand.CommandKey => "!teleport";
    string IChatCommand.Description => "〇使い方\n!k {player名}  ・・・指定したプレイヤーをキルします。";
    string IChatCommand.DisplayName => "#テレポート";

    bool ISendChatCommand.ExecuteSendChat(string argumentText, ChatController __instance)
    {
        Dictionary<string, PlayerControl> AllPlayerCheckedData = new();

        if (!TeleportStore.IsEnabled)
        {
            Logger.AddChatCommandModLog(Logger.Log.LogMessage,"IsEnable == falseです");
            VanillaRpc.SendLocalChat("そのコマンドは無効化されています");
            __instance.freeChatField.Clear();
            return false;
        }

        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
        {
             VanillaRpc.SendLocalChat("このコマンドは試合中のみ使用可能です。");
            __instance.freeChatField.Clear();
            return false;
        }
        
        for (int i = 0; i < PlayerControl.AllPlayerControls.Count; i++)
        {
            PlayerControl player = PlayerControl.AllPlayerControls[i];
            var playerName = player.Data.PlayerName;
            AllPlayerCheckedData.Add(playerName,player);
        }

        if (AllPlayerCheckedData.TryGetValue(argumentText,out PlayerControl? argumentplayer))
        {
            VanillaRpc.MurderPlayer(argumentplayer);
            VanillaRpc.SendLocalChat($"{argumentText} を処刑しました。");
            __instance.freeChatField.Clear();
            return false;
        }
        else
        {
            VanillaRpc.SendLocalChat($"{argumentText} というプレイヤー名が見つかりませんでした。");
            __instance.freeChatField.Clear();
            return false;
        
        }
    }
}


class KillSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "Teleport";
    string IChatCommand.CommandKey => "!teleport on";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#有効化";

    bool ISendChatCommand.ExecuteSendChat(string argumentText, ChatController __instance)
    {
        KillStore.IsEnabled = true;
        VanillaRpc.SendAllClientsChat("キルコマンドを有効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}

class KillSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "Teleport";
    string IChatCommand.CommandKey => "!teleport off";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#無効化";

    bool ISendChatCommand.ExecuteSendChat(string argumentText, ChatController __instance)
    {
        KillStore.IsEnabled = false;
        VanillaRpc.SendAllClientsChat("キルコマンドを無効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}
