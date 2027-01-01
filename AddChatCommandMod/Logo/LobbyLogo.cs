using UnityEngine;

namespace AddChatCommandMod;

public static class LobbyLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Vector2 position = new(-5f, 0f);
    const float rotationZ = 0f;
    const float size = 0.575f;
    public static void ShowLogo(HudManager __instance)
    {
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var parentMapButton = __instance.MapButton.gameObject.transform?.parent.gameObject ?? __instance.MapButton.gameObject;

        Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(LogoFileName);
        if (LogoSprite == null)
        {
            Sprite.Destroy(LogoSprite);
            return;
        }

        GameObject logoGO = new();
        var referenceType = SpriteRendererHelper.ReferenceOfTransform.ParentBounds;
        SpriteRendererHelper.SetUpSpriteRenderer(parentMapButton, logoGO, referenceType, LogoSprite, position, rotationZ, size);
    }
}

public static class InGameLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Vector2 position = new(0.05f, 0.9f);
    const float rotationZ = 0f;
    const float size = 0.575f;
    public static void ShowLogo()
    {
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var parentScreen = HudManager.Instance.FullScreen.gameObject.transform.parent?.gameObject ?? HudManager.Instance.FullScreen.gameObject;

        Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(LogoFileName);
        if (LogoSprite == null)
        {
            Sprite.Destroy(LogoSprite);
            return;
        }

        GameObject logoGO = new();
        var referenceType = SpriteRendererHelper.ReferenceOfTransform.ParentBounds;
        SpriteRendererHelper.SetUpSpriteRenderer(parentScreen, logoGO, referenceType, LogoSprite, position, rotationZ, size);
    }
}