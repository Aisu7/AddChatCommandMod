using System.Drawing;
using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
class MainMenuLogo
{
    const string LogoFileName = "AddChatCommandMod.AddChatCommandMod.Resources.Images.AddChatCommandMod-Logo.png";
    static Sprite LogoSprite = new();
    static Vector3 position = new(0,0,0);
    static Vector2 size = new(2,2);
    static void Postfix(MainMenuManager __instance)
    {
        Transform? rightPanel = __instance.gameModeButtons.transform.parent;

        Sprite? LogoSprite = Sprites.CreateTexture2D(LogoFileName);
        if (LogoSprite == null)
            return;
        Sprites.SetUpSprite(rightPanel.gameObject,LogoSprite,position,size);
    }
}