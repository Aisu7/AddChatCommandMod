using UnityEngine;

namespace AddChatCommandMod;

public static class Logo
{
        
    public enum LogoMode
    {
<<<<<<< HEAD
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var parentMapButton = HudManager.Instance.FullScreen.gameObject.transform?.parent.gameObject ?? HudManager.Instance.MapButton.gameObject;
=======
        MainMenu,
        Lobby,
        InGame,
    }
    
    public static void ShowLogo(object __instance, LogoMode logoMode)
    {
        
        private record LogoConfig(object utusumono, object oyaninarumono, Vector2 position, float rotationZ, float size);
>>>>>>> 770e41cf6556460cb4a7f56152597e61d0562896

        if (logoMode = LogoMode.MainMenu)
        {
            
            const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png"
            Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(LogoFileName);
            if (LogoSprite == null)
            {
                Sprite.Destroy(LogoSprite);
                return;
            }
            //LogoConfig logoData = new(__instance.button)
            Vector2 position = new(-5f, 0f), rotationZ = 0f, size = 0.575f);
        }
        else if (logoMode == LogoMode.Lobby)
        {
            LogoConfig logoData new();
        }
        else if (logoMode == LogoMode.InGame)
        {
            LogoConfig logoData new();
        }
        
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var parentScreen = HudManager.Instance.FullScreen.gameObject.transform.parent?.gameObject ?? HudManager.Instance.FullScreen.gameObject;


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
