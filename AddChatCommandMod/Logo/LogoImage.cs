using UnityEngine;

namespace AddChatCommandMod;


public static class LogoImage
{
    static Texture2D texture = new (2,2);
    static byte[] namaewakarann = ResourcesManager.GetBytes("Logo");
    ImageConversion.LoadImage(texture, kari);
}
