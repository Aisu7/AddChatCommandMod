using Il2CppSystem.CodeDom;
using UnityEngine;

namespace AddChatCommandMod;


static class SpriteHelper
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
    public enum ReferenceOfTransform
    {
        Local,
        ParentGO,    
    }
    
    public static void SetSpriteRenderer(
        GameObject parentGO,
        GameObject childrenGO,
        ReferenceOfTransform referenceType,
        Sprite sp,
        Vector2 pos,
        float rotZ,
        Vector2 scl,
        int sortingOrderOffset = 1)
    {
        var childrenSpRenderer = childrenGO.GetComponent<SpriteRenderer>() ?? childrenGO.AddComponent<SpriteRenderer>();
        childrenSpRenderer.sprite = sp;
        var parentSpRenderer = parentGO.GetComponent<SpriteRenderer>();
        // 前面後面の設定
        // 親がある場合のみ設定
        if (parentSpRenderer != null)
        {
            childrenSpRenderer.sortingLayerID = parentSpRenderer.sortingLayerID;
            // 秒がするレイヤー=親のレイヤー + 指定された数値分　前面に出す。
            childrenSpRenderer.sortingOrder = parentSpRenderer.sortingOrder + sortingOrderOffset;
        }


        if (referenceType == ReferenceOfTransform.Local)
        {
            parentSpRenderer = parentGO.GetComponent<SpriteRenderer>() ?? parentGO.AddComponent<SpriteRenderer>();

            Bounds bounds = parentSpRenderer.bounds; //親オブジェクトの実際の表示サイズを1としたTransformにする
            float left   = bounds.min.x; // 左端
            float right  = bounds.max.x; // 右端
            float bottom = bounds.min.y; // 下端
            float top    = bounds.max.y; // 上端

            // 上下左右の上限に収める
            float worldX = Mathf.Lerp(left, right, pos.x);
            float worldY = Mathf.Lerp(bottom, top, pos.y);
            childrenGO.transform.position = new Vector3(worldX, worldY, parentGO.transform.position.z);

            childrenGO.transform.rotation = Quaternion.Euler(0f, 0f, rotZ);

            Vector2 targetWorldSize = new Vector2(bounds.size.x * scl.x, bounds.size.y * scl.y);
            Vector2 spriteSize = sp.bounds.size; // 子スプライト自体の元のサイズ
            if (spriteSize.x > 0 && spriteSize.y > 0)
            {
                // 親のスケール影響を考慮してlocalScaleでサイズを合わせる
                Vector3 parentScale = parentGO.transform.lossyScale;
                childrenGO.transform.localScale = new Vector3(
                    (targetWorldSize.x / spriteSize.x) / parentScale.x,
                    (targetWorldSize.y / spriteSize.y) / parentScale.y,
                    1f
                );
            }
        }
        if (referenceType == ReferenceOfTransform.ParentGO)
        {
            childrenGO.transform.localPosition = pos;
            childrenGO.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
            childrenGO.transform.localScale = new Vector3(scl.x, scl.y ,1f);
        }
    }
}
