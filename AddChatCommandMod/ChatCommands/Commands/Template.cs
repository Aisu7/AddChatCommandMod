namespace AddChatCommandMod;

static class TemplateStore
{
    public static bool IsEnabled = true;
    public static string Text = "";
}

class TemplateSend : IAddChatCommand
{
    string IChatCommand.Category => "Template";
    string IChatCommand.CommandKey => "!template";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#送信";

    void IAddChatCommand.ExecuteAddChat(string[] arguments, PlayerControl sourcePlayer)
    {
        if (!MessageStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            // 各クライアントに情報は送らない
            return;
        }    

        if (MessageStore.Text == "")
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,"登録されたメッセージがありません。");
            return;
        }

        if (sourcePlayer == AmongUsClient.Instance.AmHost && !sourcePlayer.Data.IsDead)
        {
           VanillaRpc.Chat.SendAllClientsChat(MessageStore.Text); 
        }
        else
        {
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,MessageStore.Text);
        }
    }
}



class TemplateSet : ISendChatCommand
{
    string IChatCommand.Category => "Template";
    string IChatCommand.CommandKey => "!template set";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#設定";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        if (!MessageStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            __instance.freeChatField.Clear();
            return false;
        }
        //　IsNullOrWhiteSpace ⊂ IsNullOrEmpty らしい。
        if (string.IsNullOrWhiteSpace(arguments[0]))
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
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


class TemplateSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "Template";
    string IChatCommand.CommandKey => "!template on";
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

class TemplateSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "Template";
    string IChatCommand.CommandKey => "!template off";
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
