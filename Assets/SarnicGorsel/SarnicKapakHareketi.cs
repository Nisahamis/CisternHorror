using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sarnic.Gorsel
{
    public sealed class SarnicKapakHareketi : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] RectTransform arkaPlan;
        [SerializeField] Image sis, goz, su;
        [SerializeField] CanvasGroup perde;
        [SerializeField] TMP_Text dokunYazisi;
        [SerializeField, Min(.05f)] float gecis = .45f;
        float t;
        bool kapaniyor;

        void OnEnable()
        {
            t = 0;
            kapaniyor = false;
            if (perde) perde.alpha = 0;
        }

        void LateUpdate()
        {
            t += Time.unscaledDeltaTime;
            if (dokunYazisi)
                dokunYazisi.alpha = Mathf.Lerp(.68f, 1f, .5f + .5f * Mathf.Cos(t * 1.65f));
            if (arkaPlan)
            {
                arkaPlan.localScale = Vector3.one * (1.045f + .012f * Mathf.Sin(t * .24f));
                arkaPlan.anchoredPosition = new Vector2(10 * Mathf.Sin(t * .27f), 7 * Mathf.Sin(t * .37f));
            }
            if (sis) sis.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * .38f) * 82, -290);
            if (su)
            {
                float yuzey = Mathf.Repeat(t / 5f, 1);
                su.rectTransform.localScale = Vector3.one * Mathf.Lerp(.62f, 1.21f, yuzey);
                su.color = new Color(.55f, .79f, .9f, Mathf.Sin(yuzey * Mathf.PI) * .47f);
            }
            if (goz)
            {
                float an = Mathf.Repeat(t + 1, 9);
                float alfa = Mathf.Clamp01(1 - Mathf.Abs(an - 4.8f) * 2.3f);
                goz.color = new Color(1, .68f, .53f, alfa * .88f);
            }
        }

        public void OnPointerClick(PointerEventData tiklama)
        {
            if (tiklama.button != PointerEventData.InputButton.Left || kapaniyor) return;
            tiklama.Use();
            StartCoroutine(Karart());
        }

        IEnumerator Karart()
        {
            kapaniyor = true;
            if (perde)
            {
                for (float sure = 0; sure < gecis; sure += Time.unscaledDeltaTime)
                {
                    perde.alpha = Mathf.SmoothStep(0, 1, sure / gecis);
                    yield return null;
                }
            }
            gameObject.SetActive(false);
        }
    }
}
