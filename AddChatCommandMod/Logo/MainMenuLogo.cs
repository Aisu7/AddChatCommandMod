using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
class MainMenuLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Sprite LogoSprite = new();
    static Vector2 position = new(0.75f,0.75f);
    static float rotationZ = 0f;
    static float scale = 100;
    static void Postfix(MainMenuManager __instance)
    {
        var rightPanel = __instance.gameModeButtons.transform.parent.gameObject ?? __instance.gameModeButtons.gameObject;

        Sprite? LogoSprite = SpriteHelper.CreateSpriteByName(LogoFileName);
        if (LogoSprite == null)
            return;

        GameObject emptyGO = new();
        var referenceType = SpriteRendererHelper.ReferenceOfTransform.ParentBounds;
        SpriteRendererHelper.SetUpSpriteRenderer(rightPanel, emptyGO, referenceType, LogoSprite, position, rotationZ, scale);
    }
}