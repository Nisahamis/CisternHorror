using System.Collections.Generic;
using UnityEngine;

namespace Sarnic.Gorsel
{
    public sealed class SarnicGozYuvasi : MonoBehaviour
    {
        public enum Ortam { Su, SutunArkasi }

        [SerializeField] Ortam ortam;
        [SerializeField, Min(.01f)] float olcek = .65f;
        static readonly List<SarnicGozYuvasi> Yuvalar = new();

        public Ortam KonumTuru => ortam;
        public float Olcek => olcek;
        public int CizimSirasi => ortam == Ortam.Su ? 1 : 5;
        public void KonfigurasyonAta(Ortam tur, float boyut)
        {
            ortam = tur;
            olcek = boyut;
        }

        void OnEnable() => Yuvalar.Add(this);
        void OnDisable() => Yuvalar.Remove(this);

        public static SarnicGozYuvasi Sec(Camera kamera, SarnicGozYuvasi onceki = null)
        {
            if (!kamera) return null;
            SarnicGozYuvasi aday = null;
            int gorunen = 0;
            foreach (var yuva in Yuvalar)
            {
                if (!yuva || yuva == onceki || yuva.gameObject.scene != kamera.gameObject.scene) continue;
                Vector3 p = kamera.WorldToViewportPoint(yuva.transform.position);
                if (p.z <= 0 || p.x < .07f || p.x > .93f || p.y < .12f || p.y > .88f) continue;
                if (Random.Range(0, ++gorunen) == 0) aday = yuva;
            }
            return aday;
        }
    }
}
