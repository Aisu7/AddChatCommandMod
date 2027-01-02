using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

static class TextMeshProHelper : MonoBehaviour
{
    public static Sprite SetUpTextMeshPro(GameObject parentGO,
            GameObject childrenGO,
            SpriteRendererHelper.ReferenceOfTransform referenceType,
            string text,
            Vector2 position,
            float rotationZ,
            float size,
            int sortingOrderOffset = 0)
    {
         canvas = parentGO.AddComponent<Canvas>;

        TextMeshProUGUI textMeshProUGUI = new();
        textMeshProUGUI.text = text;
        textMeshProUGUI.transform.rotation.z = rotationZ;
        textMeshProUGUI.fontSize = size;
        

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
        int sortingOrderOffset = 0)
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

        if (referenceType == ReferenceOfTransform.Local)
        {
            TypeLocal(childrenGO, position, rotationZ, size);
        }

        if (referenceType == ReferenceOfTransform.ParentBounds)
        {
            if (parentSpRenderer != null)
            {
                TypeParentGO(parentGO, childrenGO, sprite, position, rotationZ, size, parentSpRenderer.bounds);
            }
            else if (parentGO.GetComponent<Collider2D>() != null)
            {
                var parentCollider2D = parentGO.GetComponent<Collider2D>();
                TypeParentGO(parentGO, childrenGO, sprite, position, rotationZ, size, parentCollider2D.bounds);
            }
            else
            {
                AddChatCommandModLog.LogMessage($"{childrenGO}を、親オブジェクト基準からローカル座標基準へと切り替えます。");
                TypeLocal(childrenGO, position, rotationZ, size);
            }
        }
    }




    private static void TypeLocal(
        GameObject childrenGO,
        Vector2 position,
        float rotationZ,
        float size)
    {
        childrenGO.transform.localPosition = position;
            childrenGO.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            childrenGO.transform.localScale = new Vector3(size, size,1f);
    }

    private static void TypeParentGO(
    GameObject parentGO, 
    GameObject childrenGO, 
    Sprite sprite, 
    Vector2 position, 
    float rotationZ, 
    float size, 
    Bounds bounds)
    {
            //親オブジェクトの実際の表示サイズを1としたTransformにする
            //座標は左下が(0,0)で右上が(1,1)となります。
            float left   = bounds.min.x; // 左端
            float right  = bounds.max.x; // 右端
            float bottom = bounds.min.y; // 下端
            float top    = bounds.max.y; // 上端

            // 上下左右の上限に収める
            float worldX = Mathf.LerpUnclamped(left, right, position.x);
            float worldY = Mathf.LerpUnclamped(bottom, top, position.y);
            childrenGO.transform.position = new Vector3(worldX, worldY, parentGO.transform.position.z);

            childrenGO.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);

            float scaleX = bounds.size.x / sprite.bounds.size.x;
            float scaleY = bounds.size.y / sprite.bounds.size.y;

            // 親のBounds内に収まる倍率
            float fitScale = Mathf.Min(scaleX, scaleY);

            // 指定倍率を適用
            float finalScale = fitScale * size;
            Vector3 parentScale = parentGO.transform.lossyScale;

            childrenGO.transform.localScale = new Vector3(
                finalScale / parentScale.x,
                finalScale / parentScale.y,
                1f);
        }
    }
