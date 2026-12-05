
using Microsoft.VisualBasic;

namespace AddChatCommandMod;

internal static class ChatCommandHelper
{
    public static void PlayerChooseHandle(string argument, bool OnlyIsAlive, Action action)
    {
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, OnlyIsAlive, action);
    }
    public static void PlayerChooseHandle(string[] arguments, bool OnlyIsAlive, Action action)
    {
        Dictionary<string, PlayerControl> AllPlayerCheckedData = new();
        
        if (arguments[0] == "me" || arguments[0] == "Me")
        {
            
        }
        for (int i = 0; i >= arguments.Length; i++)
        {
            arguments[i];

Dictionary<string, PlayerControl> AllPlayerCheckedData = new();
            for (int j = 0; j < PlayerControl.AllPlayerControls.Count; j++)
            {
                PlayerControl player = PlayerControl.AllPlayerControls[j];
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

}

