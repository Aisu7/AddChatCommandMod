
using Microsoft.VisualBasic;
using RewiredConsts;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayersByPlayerNames(string[] playersNames)
    {
        List<PlayerControl> players = new();
        for(int i = 0;i < playerName.Length;i++)
        {
            if (playerNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                players.Add(PlayerControl.LocalPlayer);
            }
            else (playerNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                
            }
            else (InGamePlayer.TryGetValue(playerNames[i], out PlayerControl? player))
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

        }
        
        var players = GetPlayersByPlayerNames(arguments);
                VanillaRpc.SendLocalChat($"{argumentText} というプレイヤー名が見つかりませんでした];
            
        }
        
    }

}

