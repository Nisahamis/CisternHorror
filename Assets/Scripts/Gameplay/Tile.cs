using System.Collections;
using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// Su üzerindeki renkli tuş. Güvenli mi, hangi satır/sütun, battı mı bilgisini tutar.
    /// Prefab kullanılacaksa: SpriteRenderer + BoxCollider2D + Tile yeterli.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class Tile : MonoBehaviour
    {
        [SerializeField] float pressScale = 0.85f;
        [SerializeField] float pressDuration = 0.15f;
        [SerializeField] float sinkDuration = 0.7f;
        [SerializeField] float shakeDuration = 0.35f;
        [SerializeField] float shakeStrength = 0.08f;
        [Header("Rota gösterimi")]
        [Tooltip("Parlarken karanlık katmanın üstüne çıkması için kullanılan Sorting Order.")]
        [SerializeField] int flashSortingOrder = 70;
        [SerializeField] float flashScale = 1.15f;

        public int Row { get; private set; }
        public int Column { get; private set; }
        public bool IsSafe { get; private set; }
        public TileColor TileColor { get; private set; }
        public bool IsSunk { get; private set; }
        public bool IsFlashing => flashAnim != null;

        SpriteRenderer sr;
        Collider2D col;
        Vector3 baseScale, basePos;
        Color baseTint;
        int baseOrder;
        Sprite normal, pressed, submerged;
        static readonly int MaterialTint = Shader.PropertyToID("_Color");
        MaterialPropertyBlock flashProperties;
        float alpha = 1f, glow;
        Coroutine anim, flashAnim;

        void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            col = GetComponent<Collider2D>();
        }

        public void Setup(int row, int column, TileColor color, bool safe, Color tint, Sprite sprite)
        {
            Row = row; Column = column; TileColor = color; IsSafe = safe;
            if (sprite != null) sr.sprite = sprite;
            normal = sr.sprite;
            baseTint = tint;
            baseScale = transform.localScale;
            basePos = transform.localPosition;
            baseOrder = sr.sortingOrder;
            ResetTile();
        }

        /// <summary>Ölümden sonra tuşu ilk haline döndürür (aynı yer, aynı renk, aynı güvenlik).</summary>
        public void ResetTile()
        {
            if (anim != null) StopCoroutine(anim);
            if (flashAnim != null) StopCoroutine(flashAnim);
            anim = flashAnim = null;
            IsSunk = false;
            alpha = 1f; glow = 0f;
            transform.localScale = baseScale;
            transform.localPosition = basePos;
            sr.sortingOrder = baseOrder;
            if (flashProperties != null) sr.SetPropertyBlock(null);
            sr.enabled = true;
            if (normal) sr.sprite = normal;
            col.enabled = true;
            ApplyColor();
        }

        public void SetStateSprites(Sprite press, Sprite sink)
        {
            pressed = press;
            submerged = sink;
        }

        public void Press() => Play(PressRoutine());
        public void Shake() => Play(ShakeRoutine());

        public void Sink(float delay = 0f)
        {
            if (IsSunk) return;
            IsSunk = true;
            col.enabled = false;
            Play(SinkRoutine(delay));
        }

        /// <summary>Rota gösterilirken doğru tuşun kısa süre parlaması.</summary>
        public void Flash(float duration)
        {
            if (!isActiveAndEnabled) return;
            if (flashAnim != null) StopCoroutine(flashAnim);
            flashAnim = StartCoroutine(FlashRoutine(duration));
        }

        void Play(IEnumerator routine)
        {
            if (!isActiveAndEnabled) return;
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(routine);
        }

        void ApplyColor()
        {
            Color glowColor = Color.Lerp(baseTint, Color.white, 0.55f);
            Color c = Color.Lerp(baseTint, glowColor, glow);
            c.a = baseTint.a * alpha;
            sr.color = c;
        }

        IEnumerator PressRoutine()
        {
            if (pressed) sr.sprite = pressed;
            for (float t = 0; t < 1f; t += Time.deltaTime / pressDuration)
            {
                transform.localScale = baseScale * (1f - (1f - pressScale) * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            transform.localScale = baseScale;
            anim = null;
        }

        IEnumerator ShakeRoutine()
        {
            if (pressed) sr.sprite = pressed;
            for (float t = 0; t < shakeDuration; t += Time.deltaTime)
            {
                transform.localPosition = basePos + (Vector3)(Random.insideUnitCircle * shakeStrength);
                yield return null;
            }
            transform.localPosition = basePos;
            anim = null;
        }

        IEnumerator SinkRoutine(float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            if (submerged) sr.sprite = submerged;
            GameEvents.RaiseTileSank(this);
            for (float t = 0; t < 1f; t += Time.deltaTime / sinkDuration)
            {
                transform.localScale = baseScale * Mathf.Lerp(1f, 0.4f, t);
                transform.localPosition = basePos + Vector3.down * (0.15f * t);
                alpha = 1f - t;
                ApplyColor();
                yield return null;
            }
            sr.enabled = false;
            anim = null;
        }

        IEnumerator FlashRoutine(float duration)
        {
            sr.sortingOrder = flashSortingOrder;
            flashProperties ??= new MaterialPropertyBlock();
            float rise = Mathf.Min(0.1f, duration * 0.25f), fall = Mathf.Min(0.15f, duration * 0.35f);
            float hold = Mathf.Max(0f, duration - rise - fall);
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                glow = t < rise ? t / rise : t < rise + hold ? 1f : 1f - (t - rise - hold) / fall;
                glow = Mathf.Clamp01(glow);
                transform.localScale = baseScale * Mathf.Lerp(1f, flashScale, glow);
                ApplyColor();
                float brightness = 1 + glow * .75f;
                flashProperties.SetColor(MaterialTint, new Color(brightness, brightness, brightness, 1));
                sr.SetPropertyBlock(flashProperties);
                yield return null;
            }
            glow = 0f;
            transform.localScale = baseScale;
            sr.sortingOrder = baseOrder;
            sr.SetPropertyBlock(null);
            ApplyColor();
            flashAnim = null;
        }
    }
}
