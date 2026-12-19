/*using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Hazel.Dtls;

namespace AddChatCommandMod
{
    public static class GameSettingsManager
    {
        public record ExGameSettings(
                    [property: JsonPropertyName("addChatCommandMod")] bool AddChatCommand,
                    [property: JsonPropertyName("maxPlayer")] byte MaxPlayer

                );
        public static void LoadJson()
        {
            byte[]? test = ResourceManager.GetBytes("gameSettings.json");
            if (test == null)
                return;

            using Stream stream = new MemoryStream(test);
            
            try
            {
                ExGameSettings? exGameSettings = JsonSerializer.Deserialize<ExGameSettings>(stream);
                if (exGameSettings == null)
                return;
                
            }
            catch (Exception ex)
            {
                AddChatCommandModLog.LogError(ex);
            }
            

        }
    }
}*/