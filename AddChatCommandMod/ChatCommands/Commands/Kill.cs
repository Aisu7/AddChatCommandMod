using InnerNet;
using Microsoft.VisualBasic;

namespace AddChatCommandMod;

static class KillStore
{
    public static bool IsEnabled = true;
}

class KillSend : ISendChatCommand
{
    string IChatCommand.Category => "Kill";
    string IChatCommand.CommandKey => "!kill";
    string IChatCommand.Description => "〇使い方\n!k {player名}  ・・・指定したプレイヤーをキルします。";
    string IChatCommand.DisplayName => "#キル";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        Dictionary<string, PlayerControl> AllPlayerCheckedData = new();

        if (!KillStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            VanillaRpc.Chat.SendLocalChat("そのコマンドは無効化されています");
            __instance.freeChatField.Clear();
            return false;
        }

        if (AmongUsClient.Instance.GameState != InnerNetClient.GameStates.Started)
        {
             VanillaRpc.Chat.SendLocalChat("このコマンドは試合中のみ使用可能です。");
            __instance.freeChatField.Clear();
            return false;
        }

        if (arguments[0].IsNullOrWhiteSpace())
        {
            VanillaRpc.Chat.SendLocalChat("〇使い方\n!kill {プレイヤー名（\",\" 区切りで複数指定可能）}");
            __instance.freeChatField.Clear();
            return false;
        }

        
        PlayerControl[] players = ChatCommandHelper.GetPlayersByPlayerNames(string.Join(" ", arguments).Split(","), true);
        VanillaRpc.Player.MurderPlayer(players);
        __instance.freeChatField.Clear();
        return false;
    }
}


class KillSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "Kill";
    string IChatCommand.CommandKey => "!kill on";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#有効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        KillStore.IsEnabled = true;
        VanillaRpc.Chat.SendAllClientsChat("キルコマンドを有効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}

class KillSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "Kill";
    string IChatCommand.CommandKey => "!kill off";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#無効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        KillStore.IsEnabled = false;
        VanillaRpc.Chat.SendAllClientsChat("キルコマンドを無効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}
