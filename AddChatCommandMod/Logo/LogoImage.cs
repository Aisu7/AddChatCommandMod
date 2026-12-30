using Il2CppSystem.CodeDom;
using UnityEngine;

namespace AddChatCommandMod;


static class SpriteHepler
{
    public static Sprite? CreateSpritebyName(string imageName)
    {
        byte[]? imageData = ResourceManager.GetBytes(imageName);
        if (imageData == null)
            return null;
        Texture2D texture = new (2,2);
        bool isSuccese = ImageConversion.LoadImage(texture, imageData);
        if (!isSuccese)
            return null;
        
        // texture.hideFlags |= HideFlags.HideAndDontSave;
        Sprite sprite = Sprite.Create(texture,
                    new Rect(0, 0, texture.width, texture.height),　//切り取り範囲
                    new Vector2(0.5f, 0.5f)); //中心
        return sprite;
    }
}

static class SpriteRendererHelper
{
    enum ReferenceOfTransform
    {
        Local,
        Screen,
        
    }
    
    public static void SetSpriteRenderer(
        GameObject parentGO,
        GameObject childrenGO,
        ReferenceOfTransform referenceType,
        Sprite sp,
        Vector2 pos,
        Vector2 rot,
        Vector2 scl)
    {
        var childrenSpRenderer = childrenGO.GetComponent<SpriteRenderer>() ?? childrenGO.AddComponent<SpriteRenderer>();
        var parentSpRenderer = parentGO.GetComponent<SpriteRenderer>() ?? parentGO.AddComponent<SpriteRenderer>();

        if (isEnabledLocal)
        Bounds bounds = parentSpRenderer.bounds; //親オブジェクトの実際の表示サイズを1としたTransformにする
        float left   = bounds.min.x; // 左端
        float right  = bounds.max.x; // 右端
        float bottom = bounds.min.y; // 下端
        float top    = bounds.max.y; // 上端
        
        spriteRenderer.sprite = sprite;
        gameobjecct.transform.position = position;
        spriteRenderer.size = scale;
    }
}
