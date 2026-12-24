using UnityEngine;

namespace CisternHorror.KorkuArayuz
{
    /// <summary>
    /// Nisa'nın çizimleri gelene kadar kullanılan, koddan üretilmiş geçici pixel art.
    /// </summary>
    static class ProceduralSprites
    {
        static readonly Color EyeCore = new Color(1f, 0.9f, 0.6f);
        static readonly Color EyeRed = new Color(1f, 0.1f, 0.05f);
        static readonly Color EyeGlow = new Color(0.6f, 0.02f, 0.02f);
        static readonly Color Tooth = new Color(0.8f, 0.78f, 0.7f);
        static readonly Color Mouth = new Color(0.25f, 0.02f, 0.02f);

        /// <summary>Kırmızı gözlü, dişli karanlık siluet. 64x64, 1 birim boyunda.</summary>
        public static Sprite Monster()
        {
            const int size = 64;
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ny = (y + 0.5f) / size * 2f - 1f;
                    float edge = (Hash(x, y) - 0.5f) * 0.25f;

                    float head = Sq(nx / 0.55f) + Sq((ny - 0.2f) / 0.6f);
                    float shoulders = Sq(nx / 0.95f) + Sq((ny + 0.75f) / 0.5f);
                    bool body = head < 1f + edge || shoulders < 1f + edge;
                    if (!body)
                    {
                        pixels[y * size + x] = Color.clear;
                        continue;
                    }

                    float shade = 0.05f + 0.06f * Mathf.Clamp01(1f - ny);
                    var color = new Color(shade * 0.8f, shade, shade * 1.1f, 1f);

                    float eye = Mathf.Min(Distance(nx, ny, -0.22f, 0.32f), Distance(nx, ny, 0.22f, 0.32f));
                    if (eye < 0.1f)
                        color = Color.Lerp(EyeCore, EyeRed, eye / 0.1f);
                    else if (eye < 0.16f)
                        color = Color.Lerp(color, EyeGlow, 1f - (eye - 0.1f) / 0.06f);

                    if (ny > -0.22f && ny < 0.02f && Mathf.Abs(nx) < 0.38f)
                    {
                        // Her dişin ortası en uzun: üst dişler aşağı, alt dişler yukarı uzanır.
                        float fromCenter = Mathf.Abs(Mathf.Repeat((nx + 0.38f) * 8f, 1f) - 0.5f) * 2f;
                        float toothLength = (1f - fromCenter) * 0.1f;
                        color = ny > 0.02f - toothLength || ny < -0.22f + toothLength ? Tooth : Mouth;
                    }

                    pixels[y * size + x] = color;
                }
            }
            return MakeSprite(pixels, size, size);
        }

        /// <summary>Karanlıkta parlayan iki kırmızı göz. 32x12, 1 birim genişliğinde.</summary>
        public static Sprite Eyes()
        {
            const int width = 32, height = 12;
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float eye = Mathf.Min(Distance(x + 0.5f, y + 0.5f, 8f, 6f), Distance(x + 0.5f, y + 0.5f, 24f, 6f));
                    Color color;
                    if (eye < 2f) color = EyeCore;
                    else if (eye < 3.5f) color = EyeRed;
                    else if (eye < 5.5f) color = new Color(EyeGlow.r, EyeGlow.g, EyeGlow.b, 1f - (eye - 3.5f) / 2f);
                    else color = Color.clear;
                    pixels[y * width + x] = color;
                }
            }
            return MakeSprite(pixels, width, height);
        }

        static Sprite MakeSprite(Color[] pixels, int width, int height)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), width);
        }

        static float Sq(float v) => v * v;

        static float Distance(float x, float y, float cx, float cy) => Mathf.Sqrt(Sq(x - cx) + Sq(y - cy));

        static float Hash(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }
    }
}
