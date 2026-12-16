
using System.Text.RegularExpressions;
using System.Linq;

namespace AddChatCommandMod;

class ChatCommandHelper
{
    public static readonly Dictionary<byte, PlayerControl> InGamePlayer = new();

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
                    duplicateplayers.Add(player.Data.PlayerName);
                }
                players.UnionWith(PlayerControl.AllPlayerControls
                                  .ToArray()
                                  .Where(p => p != null && p.Data != null)
                                  .Where(p => !onlyIsAlive || !p.Data.IsDead)
                                  );
                                  continue;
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
                    continue;
                }
            }
            else
            {
                var sortedplayer = PlayerControl.AllPlayerControls
                    .ToArray()
                    .FirstOrDefault(p => p != null && 
                                        p.Data != null && 
                                        p.Data.PlayerName != null &&
                                        p.Data.PlayerName.Equals(playersNames[i], StringComparison.OrdinalIgnoreCase) &&
                                        (!onlyIsAlive || !p.Data.IsDead));
                    
                    if (sortedplayer != null)
                    {
                        bool isUnique = players.Add(sortedplayer);
                    if (!isUnique)
                    {
                        duplicateplayers.Add(sortedplayer.Data.PlayerName);
                    }
                    continue;
                }
            }

            notfoundplayers.Add(playersNames[i]);
        }
        
        if (notfoundplayers.Count != 0)
        {
            string[] text = notfoundplayers.ToArray();
            VanillaRpc.Chat.SendLocalChat($"以下のプレイヤー名: \"{string.Join("\", ", text)}\" が見つかりませんでした。");
        }
        if (duplicateplayers.Count != 0)
        {
            string[] duplicates = duplicateplayers.GroupBy(name => name).Select(group => $"{group.Key}×{group.Count() + 1}個").ToArray();
            VanillaRpc.Chat.SendLocalChat($"以下のプレイヤー名: \"{string.Join("\", ", duplicates)}\" が重複しています。");
        }
        PlayerControl[] playerControl = players.ToArray();
        return playerControl;
    }
}
