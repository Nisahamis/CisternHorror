using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// Yükselen su = zamanlayıcı. Level 0..1 arası; 1 olunca su oyuncuya ulaşmıştır (ölüm).
    /// İlk hatada Surge() ile su aniden yükselir.
    /// Görsel: 2./3. kişi GameEvents.WaterChanged ile kendi efektlerini bağlayabilir; burada sadece suyun rengi koyulaşır.
    /// </summary>
    public class WaterController : MonoBehaviour
    {
        [Tooltip("Boşsa büyük bir su zemini oluşturulur.")]
        public SpriteRenderer waterRenderer;
        public bool usePlaceholderWater = true;
        public Color calmColor = new Color(0.02f, 0.06f, 0.08f);
        public Color dangerColor = new Color(0.08f, 0.22f, 0.24f);
        [Tooltip("Ani yükselmenin hızı (saniyede, 0..1 ölçeğinde).")]
        public float surgeSpeed = 0.6f;

        public float Level { get; private set; }
        public float RiseSpeed { get; private set; }
        public bool Running { get; set; }
        public bool IsFull => Level >= 1f;
        /// <summary>Kalan süre (saniye). Arayüzde sayaç göstermek isteyen 3. kişi kullanabilir.</summary>
        public float SecondsLeft => RiseSpeed > 0f ? Mathf.Max(0f, (1f - Level - pendingSurge) / RiseSpeed) : float.PositiveInfinity;

        float pendingSurge;

        void Awake()
        {
            if (waterRenderer == null && usePlaceholderWater)
            {
                var go = new GameObject("Water");
                go.transform.SetParent(transform, false);
                go.transform.localScale = new Vector3(60f, 400f, 1f);
                waterRenderer = go.AddComponent<SpriteRenderer>();
                waterRenderer.sprite = Placeholder.Square;
                waterRenderer.sortingOrder = -10;
            }
            ApplyVisual();
        }

        public void ResetWater(float startLevel, float riseSpeed)
        {
            Level = Mathf.Clamp01(startLevel);
            RiseSpeed = riseSpeed;
            pendingSurge = 0f;
            ApplyVisual();
            GameEvents.RaiseWaterChanged(Level);
        }

        public void Surge(float amount)
        {
            pendingSurge += amount;
            GameEvents.RaiseWaterSurge(amount);
        }

        void Update()
        {
            if (!Running || IsFull) return;
            float add = RiseSpeed * Time.deltaTime;
            if (pendingSurge > 0f)
            {
                float s = Mathf.Min(pendingSurge, surgeSpeed * Time.deltaTime);
                pendingSurge -= s;
                add += s;
            }
            Level = Mathf.Min(1f, Level + add);
            ApplyVisual();
            GameEvents.RaiseWaterChanged(Level);
        }

        void ApplyVisual()
        {
            if (waterRenderer != null) waterRenderer.color = Color.Lerp(calmColor, dangerColor, Level);
        }
    }
}
