using System.Collections;
using UnityEngine;

namespace Sarnic
{
    /// <summary>
    /// "Karanlıkta hafıza": rota gösterilirken sarnıç nispeten aydınlık, oyun başlarken ışıklar söner
    /// ve sadece karakterin etrafında küçük bir ışık kalır (tuş renkleri okunabilsin diye).
    ///
    /// Yer tutucu olarak ortası delik siyah bir katman kullanır. 2. kişi URP 2D ışıklarıyla yaparsa
    /// 'Use Placeholder Overlay' kapatılır ve GameEvents.DarknessChanged ile ışıklar ayarlanır
    /// (ör. globalLight.intensity = 1 - karanlık).
    /// </summary>
    public class DarknessController : MonoBehaviour
    {
        public bool usePlaceholderOverlay = true;
        [Tooltip("Karanlık katmanın ortalandığı nesne. Oyunda karakter, rota gösterilirken kamera.")]
        public Transform follow;
        [Tooltip("Karakterin etrafındaki ışığın yarıçapı (birim). Bir sonraki satırı göstermeli.")]
        public float lightRadius = 2.2f;
        public float softEdge = 1.4f;
        [Range(0f, 1f), Tooltip("Işık dışındaki en koyu karanlık.")]
        public float maxDarkness = 0.93f;
        [Range(0f, 1f), Tooltip("Rota gösterilirken karanlık (0 = tam aydınlık).")]
        public float previewDarkness = 0.25f;
        public float lightsOutSeconds = 1.0f;
        [Tooltip("Katmanın boyutu (birim). Ekranı her zaman kaplamalı.")]
        public float overlaySize = 40f;

        /// <summary>0 aydınlık, 1 tam karanlık.</summary>
        public float Darkness { get; private set; }

        SpriteRenderer overlay;
        Coroutine anim;

        void Awake()
        {
            if (usePlaceholderOverlay)
            {
                float half = overlaySize / 2f;
                Sprite hole = Placeholder.LightHole(512, lightRadius / half, softEdge / half, maxDarkness);
                overlay = Placeholder.CreateSprite("Darkness (placeholder)", transform, hole, Color.white, Vector2.one * overlaySize, 50);
            }
            Apply(0f);
        }

        void LateUpdate()
        {
            if (overlay != null && follow != null)
                overlay.transform.position = new Vector3(follow.position.x, follow.position.y, 0f);
        }

        public void SetInstant(float darkness)
        {
            if (anim != null) StopCoroutine(anim);
            anim = null;
            Apply(darkness);
        }

        public Coroutine FadeTo(float darkness, float seconds)
        {
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(FadeRoutine(darkness, seconds));
            return anim;
        }

        /// <summary>Işıklar titreyerek söner (oyun başlangıcı).</summary>
        public Coroutine LightsOut(float durationScale = 1f)
        {
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(LightsOutRoutine(lightsOutSeconds * durationScale));
            return anim;
        }

        /// <summary>Meşaleler bir anlığına söner ve yanar. 3. kişinin efektleri de çağırabilir.</summary>
        public Coroutine Flicker(int blinks = 2)
        {
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(FlickerRoutine(blinks));
            return anim;
        }

        IEnumerator FadeRoutine(float target, float seconds)
        {
            float from = Darkness;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                Apply(Mathf.Lerp(from, target, t / seconds));
                yield return null;
            }
            Apply(target);
            anim = null;
        }

        IEnumerator LightsOutRoutine(float seconds)
        {
            float start = Darkness;
            float step = seconds / 5f;
            Apply(1f); yield return new WaitForSeconds(step * 0.5f);
            Apply(start); yield return new WaitForSeconds(step);
            Apply(1f); yield return new WaitForSeconds(step * 0.4f);
            Apply(Mathf.Lerp(start, 1f, 0.4f)); yield return new WaitForSeconds(step * 0.6f);
            for (float t = 0; t < step * 2.5f; t += Time.deltaTime)
            {
                Apply(Mathf.Lerp(Mathf.Lerp(start, 1f, 0.4f), 1f, t / (step * 2.5f)));
                yield return null;
            }
            Apply(1f);
            anim = null;
        }

        IEnumerator FlickerRoutine(int blinks)
        {
            float start = Darkness;
            for (int i = 0; i < blinks; i++)
            {
                Apply(Mathf.Max(start, 0.9f));
                yield return new WaitForSeconds(Random.Range(0.05f, 0.12f));
                Apply(start);
                yield return new WaitForSeconds(Random.Range(0.06f, 0.18f));
            }
            anim = null;
        }

        void Apply(float darkness)
        {
            Darkness = Mathf.Clamp01(darkness);
            if (overlay != null) overlay.color = new Color(1f, 1f, 1f, Darkness);
            GameEvents.RaiseDarknessChanged(Darkness);
        }
    }
}
