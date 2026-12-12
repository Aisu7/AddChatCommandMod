namespace AddChatCommandMod;

static class WelcomeStore
{
     public static bool IsEnabled = true;
     public static string Text = "";
}

class WelcomeSend : IAddChatCommand, ISendChatCommand
{
    // Category, Description, DisplayNameはガイド側で翻訳するという流れかな。
    string IChatCommand.Category => "Welcome";
    string IChatCommand.CommandKey => "!welcome";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#送信";

    void IAddChatCommand.ExecuteAddChat(string[] arguments, PlayerControl sourcePlayer)
    {
        if (!WelcomeStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.IsEnabled);
            // 各クライアントに情報は送らない
            return;
        }

        if (WelcomeStore.Text == "")
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.Text);
            VanillaRpc.Chat.SendPrivateChat(sourcePlayer,"入室メッセージはありません。");
            return;
        }

        VanillaRpc.Chat.SendPrivateChat(sourcePlayer,WelcomeStore.Text);

    }

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance )
    {
        if (!WelcomeStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.IsEnabled);
            __instance.freeChatField.Clear();
            return true;
        }
        
        if (WelcomeStore.Text == "")
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.Text);
            VanillaRpc.Chat.SendLocalChat("登録された入室メッセージがありません。");
            __instance.freeChatField.Clear();
            return false;
        }
        VanillaRpc.Chat.SendLocalChat(WelcomeStore.Text);
        __instance.freeChatField.Clear();
        return true;
    }
}



class WelcomeSet : ISendChatCommand
{
    string IChatCommand.Category => "Welcome";
    string IChatCommand.CommandKey => "!welcome set";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#設定";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        if (!WelcomeStore.IsEnabled)
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.IsEnabled);
            __instance.freeChatField.Clear();
            return false;
        }
        //　IsNullOrWhiteSpace ⊂ IsNullOrEmpty らしい。
        if (string.IsNullOrWhiteSpace(arguments[0]))
        {
            AddChatCommandModLog.LogMessage(WelcomeStore.Text);
            VanillaRpc.Chat.SendLocalChat("Textが空です");
            __instance.freeChatField.Clear();
            return false;
        }
        if (arguments[0] == "Clear")
            WelcomeStore.Text = "";
        else
            WelcomeStore.Text = string.Join(" ", arguments); 
       // VanillaRpc.Chat.SendAllClientsChat(WelcomeStore.Text); //直す
        __instance.freeChatField.Clear();
        return false;
    }
}


class WelcomeSwitchOn : ISendChatCommand
{
    string IChatCommand.Category => "Welcome";
    string IChatCommand.CommandKey => "!welcome on";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#有効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        WelcomeStore.IsEnabled = true;
        VanillaRpc.Chat.SendAllClientsChat("入室メッセージを有効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}

class WelcomeSwitchOff : ISendChatCommand
{
    string IChatCommand.Category => "Welcome";
    string IChatCommand.CommandKey => "!welcome off";
    string IChatCommand.Description => "";
    string IChatCommand.DisplayName => "#無効化";

    bool ISendChatCommand.ExecuteSendChat(string[] arguments, ChatController __instance)
    {
        WelcomeStore.IsEnabled = false;
        VanillaRpc.Chat.SendAllClientsChat("入室メッセージを無効化しました。");
        __instance.freeChatField.Clear();
        return false;
    }
}
