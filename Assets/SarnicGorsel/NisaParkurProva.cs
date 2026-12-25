using System.Collections;
using UnityEngine;

namespace Sarnic.Gorsel
{
    // Yalnızca NisaParkurTest sahnesindeki görsel koreografi.
    public sealed class NisaParkurProva : MonoBehaviour
    {
        [SerializeField] ParkurKadrajTesti kamera;
        [SerializeField] SarnicKarakterGorseli karakter;
        [SerializeField] SarnicGorselGecis gecis;
        [SerializeField] MekanikTusGorseli[] tuslar;
        [SerializeField] bool otomatikProva = true;

        void OnEnable()
        {
            if (gecis && kamera) gecis.RotaOdagiDegisti += kamera.RotaOdagiAta;
        }

        void OnDisable()
        {
            if (!gecis || !kamera) return;
            gecis.RotaOdagiDegisti -= kamera.RotaOdagiAta;
            kamera.RotaOdagiAta(null);
        }

        IEnumerator Start()
        {
            if (!otomatikProva) yield break;
            kamera.otomatik = false;
            gecis.Karart(true);
            yield return new WaitForSecondsRealtime(.62f);
            gecis.Karart(false);
            gecis.RotaGoster(tuslar);
            yield return new WaitUntil(() => !gecis.RotaGosteriliyor);
            kamera.otomatik = true;
            karakter.Goster(SarnicKarakterGorseli.Poz.Zipla);
            yield return new WaitForSecondsRealtime(.31f);
            tuslar[0].Bas();
            karakter.Goster(SarnicKarakterGorseli.Poz.Inis);
            yield return new WaitForSecondsRealtime(.3f);
            tuslar[0].Batir();
            gecis.SuSeviyesi(1);
            yield return new WaitForSecondsRealtime(.6f);
            gecis.IlkYanlis();
            yield return new WaitForSecondsRealtime(.75f);
            gecis.BolumGorselleriniSifirla();
            yonGoster = true;
        }

        bool yonGoster;
        Vector3 son;

        void LateUpdate()
        {
            if (!kamera || !karakter) return;
            Vector3 delta = kamera.hedef.position - son;
            son = kamera.hedef.position;
            if (!yonGoster) return;
            var poz = SarnicKarakterGorseli.Poz.Bekle;
            if (delta.sqrMagnitude > .00001f)
                poz = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                    ? delta.x > 0 ? SarnicKarakterGorseli.Poz.Dogu : SarnicKarakterGorseli.Poz.Bati
                    : delta.y > 0 ? SarnicKarakterGorseli.Poz.Kuzey : SarnicKarakterGorseli.Poz.Guney;
            karakter.Goster(poz);
        }
    }
}
