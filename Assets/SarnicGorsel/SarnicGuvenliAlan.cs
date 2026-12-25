using UnityEngine;

namespace Sarnic.Gorsel
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SarnicGuvenliAlan : MonoBehaviour
    {
        RectTransform alan;
        Rect son;
        Vector2Int boyut;

        void OnEnable()
        {
            alan = (RectTransform)transform;
            boyut = default;
            Yenile();
        }

        void Update() => Yenile();

        void Yenile()
        {
            var ekran = new Vector2Int(Screen.width, Screen.height);
            if (ekran.x <= 0 || ekran.y <= 0) return;
            Rect guvenli = Screen.safeArea;
            if (guvenli == son && ekran == boyut) return;
            son = guvenli;
            boyut = ekran;
            alan.anchorMin = guvenli.min / (Vector2)ekran;
            alan.anchorMax = guvenli.max / (Vector2)ekran;
            alan.offsetMin = alan.offsetMax = Vector2.zero;
        }
    }
}
