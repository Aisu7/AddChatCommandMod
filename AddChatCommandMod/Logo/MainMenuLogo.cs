using HarmonyLib;
using UnityEngine;

namespace AddChatCommandMod;

[HarmonyPatch(typeof(MainMenuManager),nameof(MainMenuManager.Start))]
class MainMenuLogo
{
    Sprite LogoSprite = new();
    Vector3 position = new(0,0,0);
    Vector2 size = new(2,2);
    static void Postfix(MainMenuManager __instance)
    {
        Transform? rightPanel = __instance.gameModeButtons.transform.parent;
        

    }
}