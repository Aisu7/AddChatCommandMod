namespace AddChatCommandMod;

interface ISendChatCommand : IChatCommand
{
    bool ExecuteSendChat(string[] texttoken, ChatController __instance);
}
