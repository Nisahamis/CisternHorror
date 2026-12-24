using UnityEngine;

namespace Sarnic.Gorsel
{
    /// <summary>OrtamTest için geçici, yalnızca görsel kamera turu.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class ParkurKadrajTesti : MonoBehaviour
    {
        [Tooltip("Yalnızca test için kullanılan boş nesne.")]
        public Transform hedef;
        public Transform[] noktalar;
        [Min(0)] public float hiz = 3;
        [Min(0)] public float ilkBekleme = 1.5f;
        [Range(0, 1)] public float ilerleme;
        public bool otomatik = true;

        Vector3 baslangic;
        float uzunluk, bekleme;

        void OnEnable()
        {
            baslangic = transform.position;
            bekleme = ilkBekleme;
            uzunluk = 0;
            if (!hedef || noktalar == null || noktalar.Length < 2) return;
            for (int i = 1; i < noktalar.Length; i++)
            {
                if (!noktalar[i - 1] || !noktalar[i]) { uzunluk = 0; return; }
                uzunluk += Vector3.Distance(noktalar[i - 1].position, noktalar[i].position);
            }
        }

        void LateUpdate()
        {
            if (uzunluk <= 0 || !hedef) return;
            bekleme -= Time.unscaledDeltaTime;
            if (otomatik && bekleme <= 0)
                ilerleme = Mathf.Clamp01(ilerleme + hiz * Time.unscaledDeltaTime / uzunluk);

            float kalan = ilerleme * uzunluk;
            for (int i = 1; i < noktalar.Length; i++)
            {
                Vector3 a = noktalar[i - 1].position;
                Vector3 b = noktalar[i].position;
                float mesafe = Vector3.Distance(a, b);
                if (kalan <= mesafe || i == noktalar.Length - 1)
                {
                    hedef.position = Vector3.MoveTowards(a, b, kalan);
                    break;
                }
                kalan -= mesafe;
            }
            Vector3 konum = hedef.position;
            konum.z = baslangic.z;
            konum.x = Mathf.Round(konum.x * 32) / 32;
            konum.y = Mathf.Round(konum.y * 32) / 32;
            transform.position = konum;
        }

        void OnDisable()
        {
            if (Application.isPlaying) transform.position = baslangic;
        }
    }
}
