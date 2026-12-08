
using Microsoft.VisualBasic;

namespace AddChatCommandMod;

internal static class ChatCommandHelper
{
    readonly static 
    public static void
    public static void PlayerChooseHandle(string argument, bool OnlyIsAlive, Action action)
    {
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, OnlyIsAlive, action);
    }
    public static void PlayerChooseHandle(string[] arguments, bool OnlyIsAlive, Action action)
    {
        readonly static Dictionary<string, PlayerControl> AllPlayerCheckedData = new();
        
        if (arguments[0] == "me" || arguments[0] == "Me")
        {
            action()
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

}

