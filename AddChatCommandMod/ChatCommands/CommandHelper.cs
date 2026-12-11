
using Microsoft.VisualBasic;
using RewiredConsts;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayersByPlayerNames(string[] playersNames,bool OnlyIsAlive)
    {
        List<PlayerControl> players = new();
        for(int i = 0;i < playerName.Length;i++)
        {
            
            if (playerNames[i].Equals("all",StringComparison.OrdinalIgnoreCase))
            {
                //処理を書く
                players.Add(PlayerControl.AllPlayersControl.ToArray().Where(p => p != players.Contain(p),p = OnlyIsAlive : _ ? !p.IsDead);
                break;
            }
            else (playerNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                players.Add(PlayerControl.LocalPlayer);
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
        //名前がスペースの時の対策も考えたい。
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, OnlyIsAlive, action);
    }
    
    public static void PlayerChooseHandle(string[] arguments, bool OnlyIsAlive, Action<PlayerControl> action)
    {
        var players = GetPlayersByPlayerNames(arguments); 
        for(int i = 1;i <= players.Length;i++)
        {
            action(i);
        }
    }

}

