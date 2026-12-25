using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sarnic.Gorsel
{
    [DisallowMultipleComponent]
    public sealed class SarnicGorselGecis : MonoBehaviour
    {
        [SerializeField] SarnicAtmosfer atmosfer;
        [SerializeField] CanvasGroup kararma;
        [SerializeField] CanvasGroup yanlisSis;
        [SerializeField] Transform suYuzeyi;
        [SerializeField] Vector2 suHareketi = new(0, 1.5f);
        [SerializeField, Min(.05f)] float tusParlamaSuresi = .42f;
        [SerializeField, Min(0)] float tusAraligi = .12f;
        [SerializeField, Min(.01f)] float kararmaSuresi = .55f;
        [SerializeField, Min(.01f)] float sisSuresi = .6f;
        [SerializeField, Min(.01f)] float suSuresi = .9f;
        [SerializeField, Range(0, 1)] float sisOpakligi = .88f;

        Vector3 suBaslangici;
        MekanikTusGorseli parlayan;
        Coroutine rota;
        float hedefKararma, hedefSis, hedefSu, su;
        bool sisGosterildi;
        public event System.Action<Transform> RotaOdagiDegisti;

        void Awake()
        {
            if (suYuzeyi) suBaslangici = suYuzeyi.localPosition;
            if (kararma) hedefKararma = kararma.alpha;
        }

        public void OrtamAta(SarnicAtmosfer yeniAtmosfer, Transform yeniSuYuzeyi)
        {
            RotayiDurdur();
            if (suYuzeyi && suYuzeyi == yeniSuYuzeyi) suYuzeyi.localPosition = suBaslangici;
            atmosfer = yeniAtmosfer;
            suYuzeyi = yeniSuYuzeyi;
            if (suYuzeyi) suBaslangici = suYuzeyi.localPosition;
            hedefSu = su = 0;
        }

        public void RotaGoster(IReadOnlyList<MekanikTusGorseli> sira)
        {
            RotayiDurdur();
            if (sira == null || sira.Count == 0 || !isActiveAndEnabled) return;
            // Çağıran listeyi tur sırasında yeniden kullanabilir.
            var kareler = new MekanikTusGorseli[sira.Count];
            for (int i = 0; i < sira.Count; i++) kareler[i] = sira[i];
            rota = StartCoroutine(Parlat(kareler));
        }

        public void RotayiDurdur()
        {
            if (rota != null) StopCoroutine(rota);
            rota = null;
            if (parlayan) parlayan.Parlat(0);
            parlayan = null;
            if (atmosfer) atmosfer.RotaGosterimi(false);
            RotaOdagiDegisti?.Invoke(null);
        }

        public void Karart(bool kapat) => hedefKararma = kapat ? 1 : 0;
        public bool KararmaTamamlandi => !kararma || Mathf.Approximately(kararma.alpha, hedefKararma);
        public bool RotaGosteriliyor => rota != null;

        public void IlkYanlis()
        {
            if (sisGosterildi) return;
            sisGosterildi = true;
            hedefSis = sisOpakligi;
        }

        public void SuSeviyesi(float seviye) => hedefSu = Mathf.Clamp01(seviye);

        public void BolumGorselleriniSifirla()
        {
            RotayiDurdur();
            sisGosterildi = false;
            hedefSis = hedefSu = 0;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (kararma && !Mathf.Approximately(kararma.alpha, hedefKararma))
                kararma.alpha = Mathf.MoveTowards(kararma.alpha, hedefKararma, dt / kararmaSuresi);
            if (yanlisSis && !Mathf.Approximately(yanlisSis.alpha, hedefSis))
                yanlisSis.alpha = Mathf.MoveTowards(yanlisSis.alpha, hedefSis, dt / sisSuresi);
            if (!suYuzeyi || Mathf.Approximately(su, hedefSu)) return;
            su = Mathf.MoveTowards(su, hedefSu, dt / suSuresi);
            Vector2 adim = suHareketi * su;
            adim = new Vector2(Mathf.Round(adim.x * 32), Mathf.Round(adim.y * 32)) / 32;
            suYuzeyi.localPosition = suBaslangici + (Vector3)adim;
        }

        IEnumerator Parlat(MekanikTusGorseli[] sira)
        {
            if (atmosfer) atmosfer.RotaGosterimi(true);
            // Boş referanslı bir seri de ilk karede güvenli biçimde iptal edilebilir.
            yield return null;
            foreach (var tus in sira)
            {
                if (!tus) continue;
                parlayan = tus;
                RotaOdagiDegisti?.Invoke(tus.transform);
                for (float t = 0; t < tusParlamaSuresi && parlayan; t += Time.unscaledDeltaTime)
                {
                    parlayan.Parlat(Mathf.Sin(Mathf.PI * t / tusParlamaSuresi));
                    yield return null;
                }
                if (parlayan) parlayan.Parlat(0);
                parlayan = null;
                if (tusAraligi > 0) yield return new WaitForSecondsRealtime(tusAraligi);
            }
            rota = null;
            if (atmosfer) atmosfer.RotaGosterimi(false);
            RotaOdagiDegisti?.Invoke(null);
        }

        void OnDisable() => RotayiDurdur();
    }
}
