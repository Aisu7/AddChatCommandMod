
using Microsoft.VisualBasic;
using RewiredConsts;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayersByPlayerNames(string[] playersNames,bool onlyIsAlive)
    {
        HashSet<PlayerControl> players = new();
        List<string> notfoundplayers = new();
        for(int i = 0;i < playerNames.Length;i++)
        {
            
            if (playerNames[i].Equals("all",StringComparison.OrdinalIgnoreCase))
            {
                players.AddRange(PlayerControl.AllPlayersControl.ToArray().Where(p => p != null && p.Data != null).Where(p => !onlyIsAlive || !p.Data.IsDead);
                break;
            }
            else if (playerNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                players.Add(PlayerControl.LocalPlayer);
            }
            else if (InGamePlayer.TryGetValue(playerNames[i], out PlayerControl? player))
            {
                players.Add(player);
            }
            else
            {
                notfoundplayers.Add(playerNames[i]);
            }
        }
        players.
        PlayerControl[] playerControl = players.ToArray();
        return playerControl;
    }

    public static void PlayerChooseHandle(string argument, bool onlyIsAlive, Action<PlayerControl> action)
    {
        //名前がスペースの時の対策も考えたい。
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, OnlyIsAlive, action);
    }
    
    public static void PlayerChooseHandle(string[] arguments, bool onlyIsAlive, Action<PlayerControl> action)
    {
        var players = GetPlayersByPlayerNames(arguments); 
        for(int i = 1;i <= players.Length;i++)
        {
            action(i);
        }
    }

}

