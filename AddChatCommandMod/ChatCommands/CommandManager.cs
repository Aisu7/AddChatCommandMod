using System.Reflection;
namespace AddChatCommandMod;

static class Registry
{
    public static void RegisterCommands()
    {
        //  現在実行しているコードが入っているアセンブリ(dllなど)を取得する
        var assembly = Assembly.GetExecutingAssembly();

        var commandTypes = assembly.GetTypes().Where(type => type.IsClass && !type.IsAbstract 
            && !type.ContainsGenericParameters && (typeof(IAddChatCommand).IsAssignableFrom(type) 
            || typeof(ISendChatCommand).IsAssignableFrom(type)) );

        foreach (Type type in commandTypes)
        {
            object? instance = Activator.CreateInstance(type);
            if (instance == null)
            {
                continue;
            }

            if (instance is IAddChatCommand addChatCommand)
            {
                AddChatCommandManager.Commands.Add(addChatCommand.CommandKey,addChatCommand);    
            }
            if (instance is ISendChatCommand sendChatCommand)
            {
                SendChatCommandManager.Commands.Add(sendChatCommand.CommandKey,sendChatCommand);
            }
        }
    }
}

static class AddChatCommandManager
{
    public static readonly Dictionary<string,IAddChatCommand> Commands = new();

    public static void AddChatCommand(string chatMessage,PlayerControl player)
    {
        string[] tokens = chatMessage.Split(" ");
        bool isCommand = false;
        for (int tokenCount = tokens.Length; tokenCount >= 1; tokenCount--)
        {
            // さらにfor文を書かなくても、このようにかける
            // Joinは引数2←配列を.Take(番目)まで、引数1を間に挟んで組み合わせる関数
            string commandKey = string.Join(" ", tokens.Take(tokenCount));

            if (Commands.TryGetValue(commandKey, out IAddChatCommand? command))
            {
                // tokensの0からtokenCountまでスキップしてstring[]に格納する。
                string[] arguments = tokens.Skip(tokenCount).ToArray();

                Logger.AddChatCommandModLog(Logger.Log.LogInfo,$"\"{chatMessage}\" は、コマンド、 \"{command}\" としてコマンド処理されました。");
                command.ExecuteAddChat(arguments, player);
            }
        }
        if (!isCommand)
        {
            Logger.AddChatCommandModLog(Logger.Log.LogInfo,$"\"{chatMessage}\" は、非コマンドとして処理されました。");
        }
        
    }

}

static class SendChatCommandManager
{
    public static Dictionary<string,ISendChatCommand> Commands = new();

    public static bool SendChat(string chatMessage, ChatController __instance)
    {
        string[] tokens = chatMessage.Split(" ");
        for (int tokenCount = tokens.Length; tokenCount >= 1; tokenCount--)
        {
            // さらにfor文を書かなくても、このようにかける
            // Joinは引数2←配列を.Take(番目)まで、引数1を間に挟んで組み合わせる関数
            string commandKey = string.Join(" ", tokens.Take(tokenCount));

            if (Commands.TryGetValue(commandKey, out ISendChatCommand? command))
            {
                // tokensの0からtokenCountまでスキップしてstring[]に格納する。
                string[] arguments = tokens.Skip(tokenCount).ToArray();

                Logger.AddChatCommandModLog(Logger.Log.LogInfo,$"\"{chatMessage}\" は、コマンド、 \"{command}\" としてコマンド処理されました。");
                return command.ExecuteSendChat(arguments, __instance);
            }
        }
        Logger.AddChatCommandModLog(Logger.Log.LogInfo,$"\"{chatMessage}\" は、非コマンドとして処理されました。");
        return true;
    }

}
