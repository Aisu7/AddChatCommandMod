namespace AddChatCommandMod;

static class MessageStore
{
    public static bool IsEnabled = true;
    public static string Text = "";
}

class MessageSend : IAddChatCommand
{
    string IChatCommand.Category => "Message";
    string IChatCommand.CommandKey => "!message";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#送信";

    void IAddChatCommand.ExecuteAddChat(string[] arguments, PlayerControl sourcePlayer)
    {
        if (!MessageStore.IsEnabled)
        {
            // 各クライアントに情報は送らない
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            return;
        }    

        if (MessageStore.Text == "")
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,"登録されたメッセージがありません。");
            return;
        }

        if (sourcePlayer == AmongUsClient.Instance.AmHost)
        {
            var player = ChatCommandHelper.GetPlayersByPlayerNames(arguments, false);
            //書きます
        }
        else
        {
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,MessageStore.Text);
        }
    }
}



class MessageSet : ISendChatCommand
{
    string IChatCommand.Category => "Message";
    string IChatCommand.CommandKey => "!message set";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#設定";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        if (!MessageStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage(MessageStore.IsEnabled);
            __instance.freeChatField.Clear();
            return false;
        }
        //　IsNullOrWhiteSpace ⊂ IsNullOrEmpty らしい。
        if (string.IsNullOrWhiteSpace(arguments[0])) //要注意?
        {
            AddChatCommandModLog.LogMessage(arguments[0]);
            VanillaRpc.Chat.SendLocalChat("〇使い方\n!m s {設定したいテキスト}");
            __instance.freeChatField.Clear();
            return false;
        }
        if (arguments[0] == "Clear")
            MessageStore.Text = "";
        else
           MessageStore.Text = string.Join(" ", arguments);
        VanillaRpc.Chat.SendAllClientsChat(MessageStore.Text);
        __instance.freeChatField.Clear();
        return false;
    }
}


class MessageSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "Message";
    string IChatCommand.CommandKey => "!message on";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#有効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        MessageStore.IsEnabled = true;
        VanillaRpc.Chat.SendAllClientsChat("メッセージを有効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}

class MessageSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "Message";
    string IChatCommand.CommandKey => "!message off";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#無効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        MessageStore.IsEnabled = false;
        VanillaRpc.Chat.SendAllClientsChat("メッセージを無効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}
