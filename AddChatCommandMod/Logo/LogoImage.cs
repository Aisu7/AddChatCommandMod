using UnityEngine;

namespace AddChatCommandMod;


static class Sprites
{
    public static Texture2D CreateTexture2D(string imageName)
    {
        Texture2D texture = new (2,2);
        byte[] imageData = ResourcesManager.GetBytes(imageName);
        ImageConversion.LoadImage(texture, imageData);
        return texture;
    }

    enum
    {
        MainMenu,
        Guide,
        
        
    }
    public static SetUpSprite(GameObject gameobjexct, Texture2D texture, Vector2 scale,Vextor3 position,)
    {
        
        
    }
}
