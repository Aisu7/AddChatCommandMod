
using Microsoft.VisualBasic;
using RewiredConsts;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayersByPlayerNames(string[] playersNames,bool onlyIsAlive)
    {
        List<PlayerControl> players = new();
        for(int i = 0;i < playerName.Length;i++)
        {
            
            if (playerNames[i].Equals("all",StringComparison.OrdinalIgnoreCase))
            {
                
                //処理を書く
                players.AddRange(PlayerControl.AllPlayersControl.ToArray().Where(p => p != players.Contains(p)).Where(p => !onlyIsAlive || !p.Data.IsDead);
                break;
            }
            else if (playerNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                if (players.Contains(PlayerControl.LocalPlayer))
                {
                    continue;
                }
                players.Add(PlayerControl.LocalPlayer);
            }
            else if (InGamePlayer.TryGetValue(playerNames[i], out PlayerControl? player))
            {
                if (players.Contains(player))
                {
                    continue;
                }
                players.Add(player);
            }
            else
            {
                //見つかりませんでした
                continue;
            }
        }
        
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

