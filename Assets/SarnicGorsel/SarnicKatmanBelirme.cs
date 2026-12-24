using UnityEngine;

namespace Sarnic.Gorsel
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class SarnicKatmanBelirme : MonoBehaviour
    {
        [SerializeField, Min(.05f)] float sure = .22f;
        CanvasGroup katman;
        float zaman;

        void OnEnable()
        {
            katman = GetComponent<CanvasGroup>();
            katman.alpha = 0;
            zaman = 0;
        }

        void Update()
        {
            if (zaman >= sure) return;
            zaman += Time.unscaledDeltaTime;
            katman.alpha = Mathf.SmoothStep(0, 1, zaman / sure);
        }
    }
}
