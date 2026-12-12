namespace AddChatCommandMod;

static class OnMeetingStartStore
{
     public static bool IsEnabled = true;
     public static string Text = "";
}

class OnMeetingStartSend : IAddChatCommand, ISendChatCommand
{
    // Category, Description, DisplayNameはガイド側で翻訳するという流れかな。
    string IChatCommand.Category => "OnMeetingStart";
    string IChatCommand.CommandKey => "!onmeetingstart";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#送信";

    void IAddChatCommand.ExecuteAddChat(string[] arguments, PlayerControl sourcePlayer)
    {
        if (!OnMeetingStartStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            // 各クライアントに情報は送らない
            return;
        }

        if (OnMeetingStartStore.Text == "")
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,"会議開始時メッセージはありません。");
            return;
        }

        VanillaRpc.Chat.SendPrivateChat(sourcePlayer,OnMeetingStartStore.Text);

    }

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance )
    {
        if (!OnMeetingStartStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            __instance.freeChatField.Clear();
            return true;
        }
        
        if (OnMeetingStartStore.Text == "")
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
            VanillaRpc.Chat.SendLocalChat("登録された会議開始時メッセージがありません。");
            __instance.freeChatField.Clear();
            return false;
        }
        VanillaRpc.Chat.SendLocalChat(OnMeetingStartStore.Text);
        __instance.freeChatField.Clear();
        return true;
    }
}



class OnMeetingStartSet : ISendChatCommand
{
    string IChatCommand.Category => "OnMeetingStart";
    string IChatCommand.CommandKey => "!onmeetingstart set";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#設定";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        if (!OnMeetingStartStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage("IsEnable == falseです");
            __instance.freeChatField.Clear();
            return false;
        }
        //　IsNullOrWhiteSpace ⊂ IsNullOrEmpty らしい。
        if (string.IsNullOrWhiteSpace(arguments[0]))
        {
            AddChatCommandModLog.LogMessage("Text == \"\" です");
            VanillaRpc.Chat.SendLocalChat("Textが空です");
            __instance.freeChatField.Clear();
            return false;
        }
        if (arguments[0] == "Clear")
            OnMeetingStartStore.Text = "";
        else
           OnMeetingStartStore.Text = string.Join(" ", arguments); 
        VanillaRpc.Chat.SendAllClientsChat(OnMeetingStartStore.Text);
        __instance.freeChatField.Clear();
        return false;
    }
}


class OnMeetingStartSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "OnMeetingStart";
    string IChatCommand.CommandKey => "!onmeetingstart on";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#有効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        OnMeetingStartStore.IsEnabled = true;
        VanillaRpc.Chat.SendAllClientsChat("会議開始時メッセージを有効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}

class OnMeetingStartSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "OnMeetingStart";
    string IChatCommand.CommandKey => "!onmeetingstart off";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#無効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        OnMeetingStartStore.IsEnabled = false;
        VanillaRpc.Chat.SendAllClientsChat("会議開始時メッセージを無効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}
