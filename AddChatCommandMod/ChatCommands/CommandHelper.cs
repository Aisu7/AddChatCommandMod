
using System.Text.RegularExpressions;
using System.Linq;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<string, PlayerControl> InGamePlayer = new();

    public static PlayerControl[] GetPlayersByPlayerNames(string[] playersNames, bool onlyIsAlive)
    {
        HashSet<PlayerControl> players = new();
        HashSet<string> notfoundplayers = new();
        List<string> duplicateplayers = new();
        
        for(int i = 0;i < playersNames.Length;i++)
        {
            if (playersNames[i].Equals("all",StringComparison.OrdinalIgnoreCase))
            {
                foreach (PlayerControl player in players)
                {
                        duplicateplayers.Add(player.Data.name);
                }
                players.UnionWith(PlayerControl.AllPlayerControls
                                  .ToArray()
                                  .Where(p => p != null && p.Data != null)
                                  .Where(p => !onlyIsAlive || !p.Data.IsDead)
                                  );
            }
            else if (playersNames[i].Equals("me",StringComparison.OrdinalIgnoreCase))
            {
                if (PlayerControl.LocalPlayer != null &&  (!onlyIsAlive || !PlayerControl.LocalPlayer.Data.IsDead))
                {
                    bool isUnique = players.Add(PlayerControl.LocalPlayer);
                    if (!isUnique)
                    {
                        duplicateplayers.Add(playersNames[i]);
                    }
                }
            }
            else if (InGamePlayer.TryGetValue(playersNames[i], out PlayerControl? player))
            {
                bool isUnique = players.Add(player);
                if (!isUnique)
                {
                    duplicateplayers.Add(playersNames[i]);
                }
            }
            else
            {
                notfoundplayers.Add(playersNames[i]);
            }
        }
        
        if (notfoundplayers.Count != 0)
        {
            string[] text = notfoundplayers.ToArray();
            VanillaRpc.Chat.SendLocalChat($"以下のプレイヤー名: \"{string.Join("\", ", text)}\" が見つかりませんでした。");
        }
        if (duplicateplayers.Count != 0)
        {
            string[] duplicates = notfoundplayers.GroupBy(name => name).Select(group => $"{group}×{group.Count()}個").ToArray();
            VanillaRpc.Chat.SendLocalChat($"以下のプレイヤー名: \"{string.Join("\", ", duplicates)}\" が重複しています。");
        }
        PlayerControl[] playerControl = players.ToArray();
        return playerControl;
    }

                                  
    /*public static void PlayerChooseHandle(string argument, bool onlyIsAlive, Action<PlayerControl> action)
    {
        //名前がスペースの時の対策も考えたい。
        string[] arguments = argument.Split(" ");
        PlayerChooseHandle(arguments, onlyIsAlive, action);
    }*/
    
    /*public static void PlayerChooseHandle(string[] arguments, bool onlyIsAlive, Action<PlayerControl> action)
    {
        var players = GetPlayersByPlayerNames(arguments, onlyIsAlive); 
        foreach (PlayerControl player in players)
        {
            action(player);
        }
    }*/
}
