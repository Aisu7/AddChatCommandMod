using UnityEngine;

namespace AddChatCommandMod;


static class SpriteHelper
{
    public static Sprite? CreateSpriteByName(string imageName)
    {
        byte[]? imageData = ResourceManager.GetBytes(imageName);
        if (imageData == null)
            return null;
        Texture2D texture = new (2,2);
        bool isSuccess = ImageConversion.LoadImage(texture, imageData);
        if (!isSuccess)
        {
            UnityEngine.Object.Destroy(texture);
            return null;
        }
        
        // texture.hideFlags |= HideFlags.HideAndDontSave;
        var sprite = Sprite.Create(texture,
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
        ParentBounds,    
    }
    
    public static void SetUpSpriteRenderer(
        GameObject parentGO,
        GameObject childrenGO,
        ReferenceOfTransform referenceType,
        Sprite sprite,
        Vector2 position,
        float rotationZ,
        float size,
        int sortingOrderOffset = 1)
    {
        childrenGO.transform.SetParent(parentGO.transform, false);
        var childrenSpRenderer = childrenGO.GetComponent<SpriteRenderer>() ?? childrenGO.AddComponent<SpriteRenderer>();
        childrenSpRenderer.sprite = sprite;
        var parentSpRenderer = parentGO.GetComponent<SpriteRenderer>();
        // 前面後面の設定
        // 親がある場合のみ設定
        if (parentSpRenderer != null)
        {
            childrenSpRenderer.sortingLayerID = parentSpRenderer.sortingLayerID;
            // 描画するレイヤー=親のレイヤー + 指定された数値分　前面に出す。
            childrenSpRenderer.sortingOrder = parentSpRenderer.sortingOrder + sortingOrderOffset;
        }

        if (referenceType == ReferenceOfTransform.ParentBounds)
        {
            if (parentGO.GetComponent<SpriteRenderer>() != null)
            {
                TypeParentGO(parentGO, childrenGO, sprite, position, rotationZ, scale, parentSpRenderer.bounds);
            }
            else if (parentGO.GetComponent<Collider2D>() != null)
            {
                var parentCollider2D = parentGO.GetComponent<Collider2D>();
                TypeParentGO(parentGO, childrenGO, sprite, position, rotationZ, scale, parentCollider2D.bounds);
            }
            else
            {
                AddChatCommandModLog.LogMessage($"{childrenGO}を、親オブジェクト基準からローカル座標基準へと切り替えます。");
                TypeLocal(childrenGO, position, rotationZ, scale);
            }
        }
        else if (parentGO.TryGetComponent<Collider2D>(out var parentCollider2D))
        {
            TypeParentGO(parentGO, childrenGO, sprite, position, rotationZ, scale, parentCollider2D.bounds);
        }
    }




    private static void TypeLocal(
        GameObject childrenGO,
        Vector2 position,
        float rotationZ,
        Vector2 scale)
    {
        childrenGO.transform.localPosition = position;
            childrenGO.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            childrenGO.transform.localScale = new Vector3(scale.x, scale.y ,1f);
    }

    private static void TypeParentGO(GameObject parentGO, GameObject childrenGO, Sprite sprite, Vector2 position, float rotationZ, Vector2 scale, Bounds bounds)
    {
            //親オブジェクトの実際の表示サイズを1としたTransformにする
            float left   = bounds.min.x; // 左端
            float right  = bounds.max.x; // 右端
            float bottom = bounds.min.y; // 下端
            float top    = bounds.max.y; // 上端

            // 上下左右の上限に収める
            float worldX = Mathf.Lerp(left, right, position.x);
            float worldY = Mathf.Lerp(bottom, top, position.y);
            childrenGO.transform.position = new Vector3(worldX, worldY, parentGO.transform.position.z);

            childrenGO.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);

            Vector2 targetWorldSize = new Vector2(bounds.size.x * scale.x, bounds.size.y * scale.y);
            Vector2 spriteSize = sprite.bounds.size; // 子スプライト自体の元のサイズ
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
    }
