using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

// withの文字の追加をしたい
// Logファイルを新規作成
public static class MainMenuLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Vector2 position = new(0.8f, 0.1f);
    const float rotationZ = 0f;
    const float size = 0.575f;
    public static void ShowLogo(MainMenuManager __instance)
    {
        // parent==nullだと、null.gameObjectとなり参照できないので?をつける
        var rightPanel = __instance.gameModeButtons.transform.parent?.gameObject ?? __instance.gameModeButtons.gameObject;

        Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(LogoFileName);
        if (LogoSprite == null)
        {
            Sprite.Destroy(LogoSprite);
            return;
        }

        GameObject logoGO = new();
        var referenceType = SpriteRendererHelper.ReferenceOfTransform.ParentBounds;
        SpriteRendererHelper.SetUpSpriteRenderer(rightPanel, logoGO, referenceType, LogoSprite, position, rotationZ, size);
    }
}