using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
class MainMenuLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Vector2 position = new(0.75f,0.75f);
    static float rotationZ = 0f;
    static float size = 1f;
    static void Postfix(MainMenuManager __instance)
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