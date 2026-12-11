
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
            
            if (playersNames[i].Equals("all",StringComparison.OrdinalIgnoreCase))
            {
                if (players != null)
                {
                    notfoundplayers.AddRange(players.All);
                }
                players.UnionWith(PlayerControl.AllPlayersControl.ToArray().Where(p => p != null && p.Data != null).Where(p => !onlyIsAlive || !p.Data.IsDead);
            }
            else if (playersNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                bool isUnique = players.Add(PlayerControl.LocalPlayer);
                if (!isUnique)
                {
                    notfoundplayers.Add(playersNames[i]);
                }
            }
            else if (InGamePlayer.TryGetValue(playerNames[i], out PlayerControl? player))
            {
                bool isUnique = players.Add(player);
                if (!isUnique)
                {
                    notfoundplayers.Add(playersNames[i]);
                }
            }
            else
            {
                notfoundplayers.Add(playersNames[i]);
            }
        }
                                  
        if (notfoundplayers != null)
        {
            var duplicateslist = notfoundplayers.GroupBy(name => name).Where(name.Count() > 1).Select(name => $"{name}×{name.Count()}個");
            string[] text = duplicateslist.ToArray();
            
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

