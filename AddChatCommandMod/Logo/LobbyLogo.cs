using UnityEngine;

namespace AddChatCommandMod;

public static class InGameLogo
{
    public enum LogoMode
    {
        Lobby,
        InGame,
    }
    
    public static void ShowLogo(LogoMode logoMode)
    {
        private record LogoConfig(string LogoFileName, Vector2 position, float rotationZ, float size);

        if (logoMode == LogoMode.Lobby)
        {
            LobbyLogo logoData = new();
        }
        else if (logoMode == LogoMode.InGame)
        {
            InGameLogo logoData = new();
        }
        
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var parentScreen = HudManager.Instance.FullScreen.gameObject.transform.parent?.gameObject ?? HudManager.Instance.FullScreen.gameObject;

        Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(logoData.LogoFileName);
        if (LogoSprite == null)
        {
            Sprite.Destroy(LogoSprite);
            return;
        }

        GameObject logoGO = new();
        var referenceType = SpriteRendererHelper.ReferenceOfTransform.ParentBounds;
        SpriteRendererHelper.SetUpSpriteRenderer(parentScreen, logoGO, referenceType, LogoSprite, logoData.position, logoData.rotationZ, logoData.size);
    }
}

public class LobbyLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    Vector2 position = new(-5f, 0f);
    const float rotationZ = 0f;
    const float size = 0.575f;  
}

public class GameLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Vector2 position = new(0.05f, 0.9f);
    const float rotationZ = 0f;
    const float size = 0.575f;
}
