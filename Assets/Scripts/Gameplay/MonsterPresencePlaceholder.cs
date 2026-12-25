using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// SADECE TEST İÇİN. Asıl yaratık sistemi 3. kişinin (Zozan) sorumluluğunda.
    /// Bu bileşen, LevelBuilder'ın ürettiği noktaların ve GameManager'ın verdiği bilgilerin
    /// nasıl kullanılacağını gösteren basit bir örnektir: arada bir oyuncunun önündeki bir noktada
    /// oyuncuya bakan iki göz belirir ve kaybolur; rota gösterilirken satır aralarında da belirebilir.
    /// Gerçek sistem hazır olunca bu bileşeni silin ya da 'enabled' kapatın.
    /// </summary>
    public class MonsterPresencePlaceholder : MonoBehaviour
    {
        [Tooltip("Görünmeler arası süre (sn): yoğunluk 0 iken en uzun, 1 iken en kısa.")]
        public Vector2 intervalRange = new Vector2(10f, 4f);
        public float visibleSeconds = 2.5f;
        [Tooltip("Oyuncunun kaç satır önüne kadar nokta seçilsin.")]
        public int rowsAhead = 4;

        GameManager gm;
        float nextTime;
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();

        void OnEnable()
        {
            GameEvents.PreviewScareSlot += OnPreviewSlot;
            GameEvents.AttemptStarted += OnAttempt;
        }

        void OnDisable()
        {
            GameEvents.PreviewScareSlot -= OnPreviewSlot;
            GameEvents.AttemptStarted -= OnAttempt;
        }

        void OnAttempt(int _) => ScheduleNext();

        void Update()
        {
            if (gm == null) gm = GameManager.Instance;
            if (gm == null || gm.State != GameState.Playing || Time.time < nextTime) return;
            ScheduleNext();

            // Oyuncunun önündeki noktalardan biri; hiç yoksa herhangi biri.
            List<MonsterSpawnPoint> points = gm.builder.SpawnPointsAhead(gm.CurrentRow, rowsAhead);
            if (points.Count == 0) points = gm.builder.SpawnPoints;
            if (points.Count == 0) return;
            StartCoroutine(ShowEyes(points[Random.Range(0, points.Count)].position, visibleSeconds, true));
        }

        void OnPreviewSlot(Vector3 rowCenter, int row, float seconds)
        {
            if (gm == null) gm = GameManager.Instance;
            if (gm == null) return;
            List<MonsterSpawnPoint> points = gm.builder.SpawnPointsAhead(row - 1, 2);
            if (points.Count == 0) return;
            StartCoroutine(ShowEyes(points[Random.Range(0, points.Count)].position, seconds, false));
        }

        void ScheduleNext()
        {
            float k = gm != null ? gm.ScareIntensity : 0f;
            nextTime = Time.time + Mathf.Lerp(intervalRange.x, intervalRange.y, k) * Random.Range(0.7f, 1.3f);
        }

        IEnumerator ShowEyes(Vector3 pos, float seconds, bool followPlayer)
        {
            SpriteRenderer left = Get(), right = Get();
            float fade = Mathf.Min(0.4f, seconds * 0.3f);
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                // Bakış oyuncuyu takip eder: gözler oyuncuya doğru hafif kayar.
                Vector2 look = followPlayer && gm != null ? ((Vector2)(gm.PlayerPosition - pos)).normalized * 0.06f : Vector2.zero;
                left.transform.position = pos + new Vector3(-0.14f + look.x, look.y, 0f);
                right.transform.position = pos + new Vector3(0.14f + look.x, look.y, 0f);
                float a = Mathf.Min(1f, Mathf.Min(t, seconds - t) / fade);
                left.color = right.color = new Color(1f, 0.85f, 0.3f, a);
                yield return null;
            }
            left.gameObject.SetActive(false);
            right.gameObject.SetActive(false);
        }

        SpriteRenderer Get()
        {
            foreach (SpriteRenderer sr in pool)
                if (!sr.gameObject.activeSelf) { sr.gameObject.SetActive(true); return sr; }
            // Gözler karanlık katmanın (50) üstünde parlar.
            SpriteRenderer eye = Placeholder.CreateSprite("Eye (placeholder)", transform, Placeholder.Circle, Color.clear, new Vector2(0.12f, 0.08f), 56);
            pool.Add(eye);
            return eye;
        }
    }
}
