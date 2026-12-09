
using Microsoft.VisualBasic;
using RewiredConsts;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayerByPlayerName(string[] playerName)
    {
        List<PlayerControl> players = new();
        for(int i = 0;i >= playerName.Length;i++)
        {
            if (InGamePlayer.TryGetValue(playerName[i], out PlayerControl? player))
            {
                players.Add(player);
            }
            else
            {
                continue;
            }
        }
        
        PlayerControl[] playerControl = players.ToArray();
        return playerControl;
    }

    public static void PlayerChooseHandle(string argument, bool OnlyIsAlive, Action<PlayerControl> action)
    {
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, OnlyIsAlive, action);
    }
    public static void PlayerChooseHandle(string[] arguments, bool OnlyIsAlive, Action<PlayerControl> action)
    {
        Dictionary<string, PlayerControl> AllPlayerCheckedData = new();
        
        if (arguments[0].Equals("me",StringComparison.OrdinalIgnoreCase))
        {
            action(PlayerControl.LocalPlayer);
        }
        
        var players = GetPlayerByPlayerName(arguments);

            //if (AllPlayerCheckedData.TryGetValue(argumentText,out PlayerControl? argumentplayer))
            //{
                VanillaRpc.MurderPlayer(argumentplayer);
                VanillaRpc.SendLocalChat($"{argumentText} を処刑しました。");
                __instance.freeChatField.Clear();
                //return false;
            //}
            //else
            //{
                VanillaRpc.SendLocalChat($"{argumentText} というプレイヤー名が見つかりませんでした。");
                __instance.freeChatField.Clear();
                return false;
            
            //}
            
        }
        
    }

}

