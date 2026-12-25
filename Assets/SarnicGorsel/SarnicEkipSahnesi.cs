using CisternHorror;
using CisternHorror.KorkuArayuz;
using UnityEngine;

namespace Sarnic.Gorsel
{
    using GameEvents = CisternHorror.GameEvents;
    // Sahne açıkça ekip sistemlerini ister. Görsel test sahneleri bağımsız kalır.
    public sealed class SarnicEkipSahnesi : MonoBehaviour
    {
        [SerializeField] SarnicEkipArayuzu arayuz;
        [SerializeField] SarnicGorselGecis gecis;
        [SerializeField] SarnicKarakterGorseli karakter;
        [SerializeField] MekanikTusGorseli[] tuslar;
        [SerializeField] bool klavyeProvasi;

        void Awake() => HorrorBootstrap.Create(this, arayuz, klavyeProvasi);

        void OnDestroy()
        {
            if (!klavyeProvasi) return;
            HorrorProgress.UsePreviewData(false);
            HorrorProgress.ApplyVolume();
        }

        public void GorselleriAta(SarnicGorselGecis yeniGecis, SarnicKarakterGorseli yeniKarakter,
            MekanikTusGorseli[] yeniTuslar)
        {
            gecis = yeniGecis;
            karakter = yeniKarakter;
            tuslar = yeniTuslar;
        }

        void OnEnable()
        {
            GameEvents.LevelStarted += BolumBasladi;
            GameEvents.CorrectKeyPressed += DogruTus;
            GameEvents.WrongKeyPressed += YanlisTus;
            GameEvents.WaterLevelChanged += SuDegisti;
            GameEvents.PlayerDied += OyuncuOldu;
            GameEvents.LevelCompleted += BolumBitti;
            GameEvents.ReturnToMenuRequested += MenuyeDonuldu;
        }

        void OnDisable()
        {
            GameEvents.LevelStarted -= BolumBasladi;
            GameEvents.CorrectKeyPressed -= DogruTus;
            GameEvents.WrongKeyPressed -= YanlisTus;
            GameEvents.WaterLevelChanged -= SuDegisti;
            GameEvents.PlayerDied -= OyuncuOldu;
            GameEvents.LevelCompleted -= BolumBitti;
            GameEvents.ReturnToMenuRequested -= MenuyeDonuldu;
        }

        void BolumBasladi(int bolum)
        {
            if (gecis)
            {
                gecis.BolumGorselleriniSifirla();
                gecis.Karart(false);
            }
            if (karakter) karakter.Goster(SarnicKarakterGorseli.Poz.Bekle, true);
            if (tuslar == null) return;
            foreach (var tus in tuslar)
                if (tus) tus.Goster(MekanikTusGorseli.Durum.Normal);
        }

        void DogruTus(Vector3 konum)
        {
            var tus = EnYakinTus(konum);
            if (tus) tus.Bas();
        }

        void YanlisTus(int hata, Vector3 konum)
        {
            var tus = EnYakinTus(konum);
            if (tus) tus.Bas();
            if (gecis && hata == 1) gecis.IlkYanlis();
        }

        void SuDegisti(float seviye)
        {
            if (gecis) gecis.SuSeviyesi(seviye);
        }

        void OyuncuOldu(DeathCause neden, Vector3 konum)
        {
            if (gecis) gecis.RotayiDurdur();
            if (karakter) karakter.Goster(SarnicKarakterGorseli.Poz.Olum, true);
        }

        void BolumBitti(int bolum)
        {
            if (gecis) gecis.RotayiDurdur();
        }

        void MenuyeDonuldu()
        {
            if (gecis) gecis.BolumGorselleriniSifirla();
        }

        MekanikTusGorseli EnYakinTus(Vector3 konum)
        {
            MekanikTusGorseli aday = null;
            if (tuslar == null) return aday;
            float sinir = .34f * .34f;
            foreach (var tus in tuslar)
            {
                if (!tus || !tus.isActiveAndEnabled) continue;
                float mesafe = ((Vector2)(tus.transform.position - konum)).sqrMagnitude;
                if (mesafe > sinir) continue;
                sinir = mesafe;
                aday = tus;
            }
            return aday;
        }
    }
}
