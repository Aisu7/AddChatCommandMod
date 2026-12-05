namespace AddChatCommandMod;

interface IAddChatCommand : IChatCommand
{
    void ExecuteAddChat(string[] texttoken, PlayerControl sourcePlayer);
}
