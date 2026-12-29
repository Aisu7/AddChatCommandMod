using Il2CppSystem.CodeDom;
using UnityEngine;

namespace AddChatCommandMod;


static class Sprites
{
    public static Texture2D? CreateTexture2D(string imageName)
    {
        Texture2D texture = new (2,2);
        byte[]? imageData = ResourceManager.GetBytes(imageName);
        if (imageData == null)
            return null;
        bool isSuccese = ImageConversion.LoadImage(texture, imageData);
        Sprite sprite = Sprite.Create(texture,
                    new Rect(0, 0, texture.width, texture.height),　//切り取り範囲
                    new Vector2(0.5f, 0.5f)); //中心
        return texture;
    }

    public static void SetUpSprite(GameObject gameobjecct, Sprite sprite, Vector2 scale, Vector3 position)
    {
        SpriteRenderer spriteRenderer = gameobjecct.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        gameobjecct.transform.position = position;
        spriteRenderer.size = scale;
    }
}
