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
        [Min(0)] public float ilkKadrajPayi;
        [Min(0)] public float sonKadrajPayi;

        Vector3 baslangic;
        float uzunluk, bekleme;
        Transform rotaOdagi;

        public void RotaOdagiAta(Transform odak) => rotaOdagi = odak;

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

            hedef.position = RotaKonumu(ilerleme * uzunluk);
            transform.position = KadrajKonumu();
        }

        Vector3 RotaKonumu(float kalan)
        {
            for (int i = 1; i < noktalar.Length; i++)
            {
                Vector3 a = noktalar[i - 1].position;
                Vector3 b = noktalar[i].position;
                float mesafe = Vector3.Distance(a, b);
                if (kalan <= mesafe || i == noktalar.Length - 1)
                    return Vector3.MoveTowards(a, b, kalan);
                kalan -= mesafe;
            }
            return hedef.position;
        }

        public Vector3 KadrajKonumu()
        {
            float mesafe = ilerleme * uzunluk;
            float ilk = Mathf.Min(ilkKadrajPayi, uzunluk * .5f);
            float son = Mathf.Max(uzunluk - sonKadrajPayi, uzunluk * .5f);
            Vector3 konum = RotaKonumu(Mathf.Clamp(mesafe, ilk, son));
            if (rotaOdagi)
            {
                // Yatay odak iki/üç tuşluk sırayı gösterirken uç kadraj payı korunur.
                konum.x = rotaOdagi.position.x;
            }
            konum.z = baslangic.z;
            konum.x = Mathf.Round(konum.x * 32) / 32;
            konum.y = Mathf.Round(konum.y * 32) / 32;
            return konum;
        }

        void OnDisable()
        {
            if (Application.isPlaying) transform.position = baslangic;
        }
    }
}
