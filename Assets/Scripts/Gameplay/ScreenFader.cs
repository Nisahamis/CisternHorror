using System.Collections;
using UnityEngine;

namespace Sarnic
{
    /// <summary>Ekranı karartıp açar (rota gösterimi sonu, ölüm ve bölüm geçişleri). Kameraya eklenir.</summary>
    public class ScreenFader : MonoBehaviour
    {
        [Tooltip("Boşsa kameranın önüne siyah bir kare oluşturulur.")]
        public SpriteRenderer fadeRenderer;
        public Color fadeColor = Color.black;

        public float Alpha { get; private set; }
        Coroutine anim;

        void Awake()
        {
            if (fadeRenderer == null)
            {
                fadeRenderer = Placeholder.CreateSprite("Screen Fade", transform, Placeholder.Square, fadeColor, new Vector2(200f, 200f), 1000);
                fadeRenderer.transform.localPosition = new Vector3(0f, 0f, 1f);
            }
            Apply(0f);
        }

        /// <summary>Hedef saydamlığa geçer. 'yield return fader.FadeTo(1, 0.3f);' ile beklenebilir.</summary>
        public Coroutine FadeTo(float target, float seconds)
        {
            if (anim != null) StopCoroutine(anim);
            anim = StartCoroutine(FadeRoutine(target, seconds));
            return anim;
        }

        IEnumerator FadeRoutine(float target, float seconds)
        {
            float from = Alpha;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                Apply(Mathf.Lerp(from, target, t / seconds));
                yield return null;
            }
            Apply(target);
            anim = null;
        }

        void Apply(float a)
        {
            Alpha = a;
            Color c = fadeColor;
            c.a = a;
            fadeRenderer.color = c;
            fadeRenderer.enabled = a > 0.001f;
        }
    }
}
