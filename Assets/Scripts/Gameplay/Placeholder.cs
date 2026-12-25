using UnityEngine;

namespace Sarnic
{
    /// <summary>Çizimler gelene kadar kullanılan basit sprite'lar (1x1 birim).</summary>
    public static class Placeholder
    {
        static Sprite square, circle;

        public static Sprite Square => square != null ? square : (square = Make(false));
        public static Sprite Circle => circle != null ? circle : (circle = Make(true));

        static Sprite Make(bool round)
        {
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var px = new Color32[size * size];
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                bool inside = !round || (new Vector2(x + 0.5f - r, y + 0.5f - r).magnitude <= r);
                px[y * size + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        /// <summary>
        /// Ortası şeffaf, dışı siyah daire: karanlıkta karakterin etrafındaki küçük ışık.
        /// holeRadius ve softness sprite'ın yarı genişliğine oranla (0..1).
        /// </summary>
        public static Sprite LightHole(int size, float holeRadius, float softness, float outerAlpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[size * size];
            float half = size / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = new Vector2(x + 0.5f - half, y + 0.5f - half).magnitude / half;
                float a = outerAlpha * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(holeRadius, holeRadius + softness, d));
                px[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        /// <summary>Collider'sız sprite nesnesi (görsel efektler için).</summary>
        public static SpriteRenderer CreateSprite(string name, Transform parent, Sprite sprite, Color color, Vector2 size, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        /// <summary>Sprite'lı ve collider'lı nesne (dokunulabilen şeyler için).</summary>
        public static GameObject CreateBlock(string name, Transform parent, Sprite sprite, Color color, Vector2 size, int sortingOrder)
        {
            GameObject go = CreateSprite(name, parent, sprite, color, size, sortingOrder).gameObject;
            go.AddComponent<BoxCollider2D>();
            return go;
        }
    }
}
