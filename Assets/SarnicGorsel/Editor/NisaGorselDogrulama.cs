using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CisternHorror;
using CisternHorror.KorkuArayuz;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Sarnic.Gorsel
{
    using GameEvents = CisternHorror.GameEvents;
    [InitializeOnLoad]
    public static partial class NisaGorselDogrulama
    {
        const string Anahtar = "NisaGorselDogrulama";
        static readonly string[] Sahneler = { "OrtamTest", "NisaParkurTest", "NisaEkranTest", "SampleScene", "NisaEkipTest" };
        static IEnumerator kontroller;
        static int hata;
        static double sonSure;
        static double baslamaAni;

        static NisaGorselDogrulama()
        {
            if (SessionState.GetBool(Anahtar + "sirada", false)) EditorAcilisiniBekle();
            if (SessionState.GetInt(Anahtar, -1) < 0) return;
            EditorApplication.update += Izle;
        }

        [MenuItem("Sarnic/Nisa Gorsel Play Mode Dogrulamasi")]
        public static void Calistir()
            => Baslat(false);

        [MenuItem("Sarnic/Gercek Oyun Play Mode Dogrulamasi")]
        public static void GercekOyunuCalistir()
        {
            if (!Application.isBatchMode)
            {
                Baslat(true);
                return;
            }
            SessionState.SetBool(Anahtar + "sirada", true);
            EditorAcilisiniBekle();
        }

        static void EditorAcilisiniBekle()
        {
            baslamaAni = EditorApplication.timeSinceStartup + 7;
            EditorApplication.update -= HazirOluncaBaslat;
            EditorApplication.update += HazirOluncaBaslat;
        }

        static void HazirOluncaBaslat()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                baslamaAni = EditorApplication.timeSinceStartup + 3;
                return;
            }
            if (EditorApplication.timeSinceStartup < baslamaAni) return;
            SessionState.EraseBool(Anahtar + "sirada");
            EditorApplication.update -= HazirOluncaBaslat;
            Baslat(true);
        }

        static bool Gercek => SessionState.GetBool(Anahtar + "gercek", false);
        static string SahneAdi(int i) => Gercek ? "SampleScene" : Sahneler[i];

        static void Baslat(bool gercek)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            SessionState.SetBool(Anahtar + "hata", false);
            SessionState.SetBool(Anahtar + "gercek", gercek);
            SessionState.SetInt(Anahtar, 0);
            SessionState.SetBool(Anahtar + "bitti", false);
            Directory.CreateDirectory("Logs/NisaGorsel");
            EditorApplication.update -= Izle;
            EditorApplication.update += Izle;
            SahneyeGir(0);
        }

        static void SahneyeGir(int i)
        {
            Debug.Log("[NISA] Play Mode başlatılıyor: " + SahneAdi(i));
            EditorSceneManager.OpenScene(NisaGorselKurulum.SahneYolu + SahneAdi(i) + ".unity");
            EditorApplication.EnterPlaymode();
        }

        static void Izle()
        {
            int i = SessionState.GetInt(Anahtar, -1);
            if (i < 0) return;
            if (SessionState.GetBool(Anahtar + "bitti", false))
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode) Siradaki(i + 1);
                return;
            }
            if (!EditorApplication.isPlaying) return;
            if (kontroller == null)
            {
                kontroller = Gercek ? Duzlestir(GercekOyun()) : i switch
                    { 0 => Ortam(), 1 => Parkur(), 2 => Ekranlar(), 3 => Acilis(), _ => Ekip() };
                sonSure = EditorApplication.timeSinceStartup + (Gercek ? 180 : 90);
                hata = 0;
                Application.logMessageReceived += Kayit;
                Debug.Log("[NISA] Play Mode etkin: " + SahneAdi(i));
            }
            if (EditorApplication.isPaused) EditorApplication.isPaused = false;
            EditorApplication.QueuePlayerLoopUpdate();
            Adim();
        }

        static void Siradaki(int i)
        {
            if (i < (Gercek ? 1 : Sahneler.Length))
            {
                SessionState.SetInt(Anahtar, i);
                SessionState.SetBool(Anahtar + "bitti", false);
                SahneyeGir(i);
                return;
            }
            bool basarisiz = SessionState.GetBool(Anahtar + "hata", false);
            SessionState.EraseInt(Anahtar);
            EditorApplication.update -= Izle;
            Debug.Log(basarisiz ? "[NISA] SONUÇ: BAŞARISIZ" : "[NISA] SONUÇ: BAŞARILI");
            if (Application.isBatchMode) EditorApplication.Exit(basarisiz ? 1 : 0);
        }

        static void Kayit(string mesaj, string stack, LogType tip)
        {
            if (tip is LogType.Error or LogType.Exception or LogType.Assert) hata++;
        }

        static void Adim()
        {
            try
            {
                if (EditorApplication.timeSinceStartup > sonSure)
                    throw new TimeoutException("[NISA] Play Mode doğrulaması zaman aşımına uğradı.");
                if (kontroller.MoveNext()) return;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            AdimiBitir();
        }

        static void AdimiBitir()
        {
            Application.logMessageReceived -= Kayit;
            (kontroller as IDisposable)?.Dispose();
            kontroller = null;
            int i = SessionState.GetInt(Anahtar, -1);
            Debug.Log($"[NISA] {SahneAdi(i)} Play Mode Console hata sayısı: {hata}");
            if (hata > 0) SessionState.SetBool(Anahtar + "hata", true);
            SessionState.SetBool(Anahtar + "bitti", true);
            EditorApplication.ExitPlaymode();
        }

        static void Dogrula(bool sonuc, string ad)
        {
            if (!sonuc) throw new InvalidOperationException("[NISA] " + ad);
            Debug.Log("[NISA] " + ad);
        }

        static void Temel()
        {
            foreach (var kok in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var nesne in kok.GetComponentsInChildren<Transform>(true))
                {
                    if (UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(nesne.gameObject) != 0)
                        throw new InvalidOperationException("Eksik script: " + nesne.name);
                    if (PrefabUtility.GetPrefabInstanceStatus(nesne.gameObject) == PrefabInstanceStatus.MissingAsset)
                        throw new InvalidOperationException("Eksik prefab: " + nesne.name);
                }
            Debug.Log("[NISA] Eksik prefab veya script bağlantısı bulunmadı.");
        }

        static T Bul<T>() where T : Object => Object.FindAnyObjectByType<T>();

        static IEnumerator Ortam()
        {
            yield return null;
            Temel();
            var ortam = Bul<SarnicAtmosfer>();
            var kamera = Bul<ParkurKadrajTesti>();
            Dogrula(ortam && kamera, "Mevcut atmosfer ve kamera turu bağlı.");
            var pixel = kamera.GetComponent<PixelPerfectCamera>();
            Dogrula(pixel && pixel.assetsPPU == 32 && pixel.refResolutionX == 288 &&
                    pixel.refResolutionY == 512, "Mevcut kamera 32 PPU / 288×512.");
            kamera.otomatik = false;
            foreach (SarnicAtmosfer.Tema tema in Enum.GetValues(typeof(SarnicAtmosfer.Tema)))
            {
                ortam.TemaSec(tema);
                float son = Time.realtimeSinceStartup + .28f;
                while (Time.realtimeSinceStartup < son) yield return null;
                var isik = ortam.GetComponent<Light2D>();
                Dogrula(ortam.tema == tema && Mathf.Approximately(isik.intensity, tema == SarnicAtmosfer.Tema.Lanetli ? .42f : .77f),
                    "OrtamTest atmosferi: " + tema);
                var dekor = Object.FindObjectsByType<SarnicDuvarAksani>(FindObjectsInactive.Exclude);
                string simge = tema switch
                {
                    SarnicAtmosfer.Tema.Unutulmus => "KokluParmaklik",
                    SarnicAtmosfer.Tema.Lanetli => "KirikHeykel",
                    _ => "BronzAdak"
                };
                Dogrula(dekor.Any(d => d.GetComponent<SpriteRenderer>().sprite &&
                    d.GetComponent<SpriteRenderer>().sprite.name == simge), "Atmosfere özgü duvar dekoru: " + simge);
                Cek("OrtamTest_" + tema, kamera.GetComponent<Camera>(), 576, 1024);
            }
            foreach (float p in new[] { .30f, .68f, 1f })
            {
                kamera.ilerleme = p;
                float son = Time.realtimeSinceStartup + .15f;
                while (Time.realtimeSinceStartup < son) yield return null;
                Kadraj(kamera);
                Cek("OrtamTest_kadraj_" + Mathf.RoundToInt(p * 100), kamera.GetComponent<Camera>(), 576, 1024);
            }
        }

        static void Kadraj(ParkurKadrajTesti kamera)
        {
            Vector2 konum = kamera.transform.position;
            Vector2 hesaplanan = kamera.KadrajKonumu();
            Vector2 oyuncu = (Vector2)kamera.hedef.position - konum;
            var pixel = kamera.GetComponent<PixelPerfectCamera>();
            Vector2 yarim = new Vector2(pixel.refResolutionX, pixel.refResolutionY) / (2f * pixel.assetsPPU);
            Dogrula(Vector2.Distance(konum, hesaplanan) < .024f &&
                Mathf.Abs(oyuncu.x) < yarim.x && Mathf.Abs(oyuncu.y) < yarim.y,
                "Kamera piksel ızgarasında ve takip hedefi görünür.");
        }

        static IEnumerator Parkur()
        {
            yield return null;
            Temel();
            var prova = Bul<NisaParkurProva>();
            prova.enabled = false;
            prova.StopAllCoroutines();
            var efekt = Bul<SarnicGorselGecis>();
            efekt.Karart(false);
            var kamera = Bul<ParkurKadrajTesti>();
            kamera.otomatik = false;
            kamera.ilerleme = 0;
            yield return null;
            yield return null;
            Dogrula(kamera.transform.position.y - kamera.hedef.position.y > 5f,
                "Başlangıç kadrajı gereksiz alt boşluğu sınırlıyor.");
            var moduller = GameObject.Find("Moduler Parkur").GetComponentsInChildren<SarnicModul>();
            Dogrula(moduller.Length == 8, "Sekiz modül: düz, sağ ve sol dönüş.");
            var suKarolari = new HashSet<Vector2Int>();
            foreach (var modul in moduller)
                foreach (var suKarosu in modul.SuKarolari())
                {
                    Vector3 p = suKarosu.transform.position * 2;
                    if (!suKarolari.Add(new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y))) ||
                        Quaternion.Angle(suKarosu.transform.rotation, Quaternion.identity) > .01f)
                        throw new InvalidOperationException("Su karosu çakışması veya desen yönü: " + suKarosu.name);
                }
            Dogrula(suKarolari.Count == 462, "462 su karosu, çakışma yok ve desen yönleri aynı.");
            Dogrula(moduller.SelectMany(m => m.SuDalgalari()).All(d =>
                Quaternion.Angle(d.transform.rotation, Quaternion.identity) < .01f),
                "Mevcut dalga karelerinin yönü tüm modüllerde aynı.");
            for (int i = 1; i < moduller.Length; i++)
            {
                var onceki = moduller[i - 1];
                var sonraki = moduller[i];
                Dogrula(Vector3.Distance(onceki.cikis.position, sonraki.giris.position) < .001f &&
                        Vector3.Dot(onceki.cikis.up, sonraki.giris.up) > .999f &&
                        onceki.suGenisligi == sonraki.suGenisligi,
                    $"Birleşim {i}: {onceki.name} → {sonraki.name}, eksen / genişlik / konum.");
                var nokta = onceki.cikis;
                for (int x = -3; x <= 3; x++)
                    for (int y = -1; y <= 1; y += 2)
                    {
                        Vector3 p = (nokta.position + nokta.right * x + nokta.up * y * .5f) * 2;
                        if (!suKarolari.Contains(new Vector2Int(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y))))
                            throw new InvalidOperationException("Birleşimde eksik su karosu: " + i);
                    }
                kamera.ilerleme = ParkurOrani(kamera, nokta.position);
                float son = Time.realtimeSinceStartup + .12f;
                while (Time.realtimeSinceStartup < son) yield return null;
                Cek("Birlesim_" + i, kamera.GetComponent<Camera>(), 576, 1024);
            }

            var cikis = Bul<SarnicCikisKadraj>().transform;
            var kapi = cikis.Find("GotikCikis").gameObject;
            var yansima = cikis.Find("KapiYansimasi").gameObject;
            for (int i = 0; i < 5; i++)
            {
                kamera.ilerleme = new[] { .03f, .31f, .49f, .65f, .98f }[i];
                float son = Time.realtimeSinceStartup + .18f;
                while (Time.realtimeSinceStartup < son) yield return null;
                Kadraj(kamera);
                Dogrula(kapi.activeSelf == (i == 4) && yansima.activeSelf == kapi.activeSelf,
                    "Kapı ve yansıma görünürlüğü, kadraj " + i);
                Cek("Parkur_" + i, kamera.GetComponent<Camera>(), 576, 1024);
            }
            Dogrula(kamera.hedef.position.y - kamera.transform.position.y > 5f,
                "Çıkış kadrajı gereksiz üst boşluğu sınırlıyor.");
            var yuvalar = Object.FindObjectsByType<SarnicGozYuvasi>(FindObjectsInactive.Exclude);
            Dogrula(yuvalar.Count(y => y.KonumTuru == SarnicGozYuvasi.Ortam.Su && y.CizimSirasi == 1) == 2 &&
                yuvalar.Count(y => y.KonumTuru == SarnicGozYuvasi.Ortam.SutunArkasi && y.CizimSirasi == 5) == 1,
                "Su ve sütun arkası göz yuvaları doğru çizim sıralarında.");

            kamera.ilerleme = .04f;
            var ortam = Bul<SarnicAtmosfer>();
            var isik = ortam.GetComponent<Light2D>();
            var ilkIsik = ortam.aydinlik * .77f;
            var tuslar = Object.FindObjectsByType<MekanikTusGorseli>(FindObjectsInactive.Exclude);
            Dogrula(tuslar.Length == 5 && tuslar.All(t => t.normal && t.basilmis && t.suyaBatma),
                "İkili ve üçlü dizilim, beş renk ve üç durum bağlı.");
            efekt.RotaGoster(tuslar);
            float parla = Time.realtimeSinceStartup + .22f;
            while (Time.realtimeSinceStartup < parla) yield return null;
            var renkBlogu = new MaterialPropertyBlock();
            tuslar[0].GetComponent<SpriteRenderer>().GetPropertyBlock(renkBlogu);
            Dogrula(renkBlogu.HasColor(Shader.PropertyToID("_Color")) && isik.intensity > ilkIsik,
                "İlk tuş parlıyor ve rota aydınlatması geçiş yapıyor.");
            Cek("Efekt_Rota", kamera.GetComponent<Camera>(), 576, 1024);
            float rotaSon = Time.realtimeSinceStartup + 3.6f;
            while (efekt.RotaGosteriliyor && Time.realtimeSinceStartup < rotaSon) yield return null;
            Dogrula(!efekt.RotaGosteriliyor, "Sıralı rota gösterimi tamamlandı.");
            tuslar[0].Bas();
            Dogrula(tuslar[0].GetComponent<SpriteRenderer>().sprite == tuslar[0].basilmis, "Tuş basma karesi.");
            tuslar[0].Batir();
            efekt.IlkYanlis();
            efekt.SuSeviyesi(1);
            float bekle = Time.realtimeSinceStartup + 1.2f;
            while (Time.realtimeSinceStartup < bekle) yield return null;
            Dogrula(tuslar[0].GetComponent<SpriteRenderer>().sprite == tuslar[0].suyaBatma &&
                efekt.transform.Find("IlkYanlisSis").GetComponent<CanvasGroup>().alpha > .8f &&
                GameObject.Find("Yukselen Su Kenari").transform.position.y > 2.9f,
                "Tuş batma, ilk yanlış sisi ve su yükselmesi.");
            Cek("Efekt_IlkYanlis", kamera.GetComponent<Camera>(), 576, 1024, efekt.GetComponent<Canvas>());
            efekt.Karart(true);
            bekle = Time.realtimeSinceStartup + .8f;
            while (Time.realtimeSinceStartup < bekle) yield return null;
            Dogrula(efekt.KararmaTamamlandi && efekt.transform.Find("Kararma").GetComponent<CanvasGroup>().alpha == 1,
                "Bölüm geçişinde tam kararma.");
            Cek("Efekt_Kararma", kamera.GetComponent<Camera>(), 576, 1024, efekt.GetComponent<Canvas>());
            efekt.BolumGorselleriniSifirla();
            efekt.Karart(false);
            var karakter = Bul<SarnicKarakterGorseli>();
            Dogrula(karakter.transform.lossyScale.x > 1.2f, "Fenerci portre kadrajında büyütüldü.");
            var animator = karakter.GetComponent<Animator>();
            foreach (SarnicKarakterGorseli.Poz poz in Enum.GetValues(typeof(SarnicKarakterGorseli.Poz)))
            {
                karakter.Goster(poz, true);
                float son = Time.realtimeSinceStartup + .16f;
                while (Time.realtimeSinceStartup < son) yield return null;
                Dogrula(animator.GetCurrentAnimatorStateInfo(0).IsName(poz.ToString()) &&
                    karakter.GetComponentInChildren<SpriteRenderer>().sprite.name.StartsWith(poz.ToString()),
                    "Karakter durumu: " + poz);
            }
        }

        static float ParkurOrani(ParkurKadrajTesti kamera, Vector3 konum)
        {
            float toplam = 0;
            float aday = 0;
            for (int i = 1; i < kamera.noktalar.Length; i++)
            {
                toplam += Vector3.Distance(kamera.noktalar[i - 1].position, kamera.noktalar[i].position);
                if (Vector3.Distance(kamera.noktalar[i].position, konum) < .01f) aday = toplam;
            }
            return toplam > 0 ? aday / toplam : 0;
        }

        static IEnumerator Ekranlar()
        {
            yield return null;
            Temel();
            var prova = Bul<NisaEkranProva>();
            var kamera = Bul<Camera>();
            for (int i = 0; i < NisaGorselKurulum.Ekranlar.Length; i++)
            {
                prova.Goster(i);
                yield return null;
                float acildi = Time.realtimeSinceStartup + .30f;
                while (Time.realtimeSinceStartup < acildi) yield return null;
                var canvas = Bul<Canvas>();
                bool dokunulur = canvas.name == "Acilis"
                    ? canvas.TryGetComponent<SarnicKapakHareketi>(out _) && !canvas.GetComponentInChildren<Button>()
                    : canvas.GetComponentInChildren<Selectable>() != null;
                Dogrula(canvas.name == NisaGorselKurulum.Ekranlar[i] && canvas.GetComponent<CanvasScaler>() &&
                    dokunulur,
                    "UI prefab örneği: " + NisaGorselKurulum.Ekranlar[i]);
                foreach (var boyut in new[] { new Vector2Int(1080, 1920), new Vector2Int(1080, 2400), new Vector2Int(1440, 2960) })
                    Cek(canvas.name + "_" + boyut.x + "x" + boyut.y, kamera, boyut.x / 2, boyut.y / 2, canvas);
            }
        }

        static IEnumerator Acilis()
        {
            yield return null;
            Temel();
            var kamera = Camera.main;
            var acilis = GameObject.Find("Acilis");
            var canvas = acilis.GetComponent<Canvas>();
            var arka = canvas.transform.Find("ArkaPlan").GetComponent<Image>();
            Dogrula(arka.sprite.name == "KapakSarnic" && kamera.backgroundColor.b < .1f,
                "SampleScene açılışı mavi boşluk yerine sarnıç kadrajını gösteriyor.");
            Cek("SampleScene_acilis", kamera, 540, 960, canvas);
            var goz = acilis.transform.Find("Uzaktaki Gözler").GetComponent<Image>();
            float gozuBekle = Time.realtimeSinceStartup + 6f;
            while (goz.color.a < .20f && Time.realtimeSinceStartup < gozuBekle) yield return null;
            Dogrula(goz.color.a >= .20f, "Sinematik açılışta uzaktaki gözler kısa süre belirdi.");
            Cek("SampleScene_goz", kamera, 540, 960, canvas);
            acilis.GetComponent<SarnicKapakHareketi>().OnPointerClick(new PointerEventData(EventSystem.current));
            float son = Time.realtimeSinceStartup + .75f;
            while (acilis.activeSelf && Time.realtimeSinceStartup < son) yield return null;
            var ui = Bul<HorrorUI>();
            var menu = ui.transform.Find("HorrorCanvas/Menu");
            Dogrula(!acilis.activeSelf && ui && !Bul<HorrorTestKeys>() &&
                menu.GetComponent<CanvasGroup>().alpha == 1 &&
                menu.Find("StartButton").GetComponent<Button>().interactable == (GameManager.Instance != null),
                "Açılış ekip menüsüne geçiyor ve test tuşları kapalı.");
        }

        static IEnumerator Ekip()
        {
            string[] anahtarlar = { "CisternHorror.BestLevel", "CisternHorror.Muted" };
            var degerler = anahtarlar.Select(k => PlayerPrefs.HasKey(k) ? (int?)PlayerPrefs.GetInt(k) : null).ToArray();
            float oncekiSes = AudioListener.volume;
            try
            {
                yield return null;
                Temel();
                var ui = Bul<HorrorUI>();
                var korku = Bul<MonsterDirector>();
                var ses = Bul<HorrorAudio>();
                var ekip = Bul<SarnicEkipArayuzu>();
                var kamera = Camera.main;
                var gecis = Bul<SarnicGorselGecis>();
                var karakter = Bul<SarnicKarakterGorseli>();
                var yankilar = Bul<SarnicSuYankisi>();
                Dogrula(ui && korku && ses && ekip && kamera && gecis && karakter && Bul<HorrorTestKeys>(),
                    "Özgün ekip bileşenleri ve prova sahnesinin görsel referansları bağlı.");
                var kok = ui.transform.Find("HorrorCanvas");
                var menu = kok.Find("Menu");
                menu.Find("NasilOynanir").GetComponent<Button>().onClick.Invoke();
                var yardim = ekip.transform.Find("NasilOynanir(Clone)");
                Dogrula(yardim && yardim.gameObject.activeSelf, "Ana menüden oynanış kartı açılıyor.");
                yardim.Find("GuvenliAlan/Geri").GetComponent<Button>().onClick.Invoke();
                Dogrula(!yardim.gameObject.activeSelf, "Oynanış kartı ana menüye geri dönüyor.");
                menu.Find("Ayarlar").GetComponent<Button>().onClick.Invoke();
                var ayarlar = ekip.transform.Find("Ayarlar(Clone)");
                Dogrula(ayarlar.gameObject.activeSelf, "Gotik ayarlar prefab'ı ekip menüsünden açılıyor.");
                var sesDugmesi = ayarlar.Find("GuvenliAlan/SesAyarlari/Ses").GetComponent<Button>();
                string etiket = sesDugmesi.GetComponentInChildren<TMP_Text>().text;
                sesDugmesi.onClick.Invoke();
                Dogrula(etiket != sesDugmesi.GetComponentInChildren<TMP_Text>().text, "Mevcut ses aç/kapat düğmesi ayarlara bağlı.");
                ayarlar.Find("GuvenliAlan/Geri").GetComponent<Button>().onClick.Invoke();
                menu.Find("StartButton").GetComponent<Button>().onClick.Invoke();
                var hud = kok.Find("HUD");
                Dogrula(hud.gameObject.activeSelf && !GameEvents.IsPaused, "Ekip test tuşları sahnede bölümü başlattı.");
                hud.Find("PauseButton").GetComponent<Button>().onClick.Invoke();
                Dogrula(GameEvents.IsPaused && Time.timeScale == 0, "Zozan duraklatma akışı bağlı.");
                kok.Find("Pause/ResumeButton").GetComponent<Button>().onClick.Invoke();
                Dogrula(!GameEvents.IsPaused && Time.timeScale == 1, "Zozan devam et akışı bağlı.");

                var tus = Bul<MekanikTusGorseli>();
                GameEvents.RaiseCorrectKeyPressed(tus.transform.position);
                Dogrula(tus.durum == MekanikTusGorseli.Durum.Basilmis, "Doğru tuş olayından Nisa'nın basma karesi tetiklendi.");
                Dogrula(yankilar && yankilar.GetComponentsInChildren<SpriteRenderer>().Any(r =>
                    r.enabled && Vector2.Distance(r.transform.position, tus.transform.position) < .01f),
                    "Platform etkileşimi havuzdan su yankısı başlattı.");
                kamera.aspect = 9 / 16f;
                kamera.orthographicSize = 8;
                var yuvalar = Object.FindObjectsByType<SarnicGozYuvasi>(FindObjectsInactive.Exclude);
                foreach (var ortam in new[] { SarnicGozYuvasi.Ortam.Su, SarnicGozYuvasi.Ortam.SutunArkasi })
                {
                    foreach (var yuva in yuvalar) yuva.enabled = yuva.KonumTuru == ortam;
                    GameEvents.RaiseWrongKeyPressed(1, tus.transform.position);
                    yield return null;
                    var goz = korku.transform.Find("MonsterEyes").GetComponent<SpriteRenderer>();
                    Dogrula(goz.gameObject.activeSelf && yuvalar.Any(y =>
                        y.isActiveAndEnabled && Vector3.Distance(y.transform.position, goz.transform.position) < .01f &&
                        y.CizimSirasi == goz.sortingOrder), "Zozan'ın göz efekti görsel yuvaya yerleşti: " + ortam);
                }
                foreach (var yuva in yuvalar) yuva.enabled = true;

                GameEvents.RaiseWaterLevelChanged(1);
                float an = Time.realtimeSinceStartup + 1.1f;
                while (Time.realtimeSinceStartup < an) yield return null;
                Dogrula(gecis.transform.Find("IlkYanlisSis").GetComponent<CanvasGroup>().alpha > .8f &&
                    GameObject.Find("Yukselen Su Kenari").transform.position.y > 2.9f,
                    "Ortak olaylardan ilk yanlış bariyeri ve su seviyesi tetiklendi.");
                GameEvents.RaisePlayerDied(DeathCause.Drowned, karakter.transform.position);
                an = Time.realtimeSinceStartup + 2.05f;
                while (Time.realtimeSinceStartup < an) yield return null;
                Dogrula(karakter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Olum") &&
                    kok.Find("Death").GetComponent<CanvasGroup>().alpha > .8f,
                    "Zozan saldırısı, Fenerci ölüm animasyonu ve ölüm ekranı aynı olaydan çalıştı.");
                GameEvents.RaiseLevelStarted(1);
                GameEvents.RaiseLevelCompleted(1);
                var sonuc = ekip.transform.Find("BolumTamamlamaRekor(Clone)");
                Dogrula(sonuc.gameObject.activeSelf && !korku.transform.Find("Monster").gameObject.activeSelf,
                    "Bölüm tamamlanınca gotik sonuç ekranı canavar görseli kapanmışken açıldı.");
                Dogrula(anahtarlar.Select(k => PlayerPrefs.HasKey(k) ? (int?)PlayerPrefs.GetInt(k) : null)
                    .SequenceEqual(degerler), "Klavye provası gerçek rekor ve ses tercihlerini değiştirmiyor.");
                an = Time.realtimeSinceStartup + .30f;
                while (Time.realtimeSinceStartup < an) yield return null;
                Cek("Ekip_Sonuc", kamera, 540, 960, sonuc.GetComponent<Canvas>());
            }
            finally
            {
                for (int i = 0; i < anahtarlar.Length; i++)
                    if (degerler[i].HasValue) PlayerPrefs.SetInt(anahtarlar[i], degerler[i].Value);
                    else PlayerPrefs.DeleteKey(anahtarlar[i]);
                PlayerPrefs.Save();
                AudioListener.volume = oncekiSes;
            }
        }

        static void Cek(string ad, Camera kamera, int genislik, int yukseklik, Canvas ui = null)
        {
            var hedef = RenderTexture.GetTemporary(genislik, yukseklik, 24);
            var onceki = RenderTexture.active;
            var eskiHedef = kamera.targetTexture;
            Texture2D kare = null;
            try
            {
                if (ui)
                {
                    kamera.targetTexture = hedef;
                    ui.renderMode = RenderMode.ScreenSpaceCamera;
                    ui.worldCamera = kamera;
                    Canvas.ForceUpdateCanvases();
                }
                var istek = new UniversalRenderPipeline.SingleCameraRequest { destination = hedef };
                if (!RenderPipeline.SupportsRenderRequest(kamera, istek))
                    throw new InvalidOperationException("URP ekran çıktısı desteklenmiyor.");
                RenderPipeline.SubmitRenderRequest(kamera, istek);
                RenderTexture.active = hedef;
                kare = new Texture2D(genislik, yukseklik, TextureFormat.RGB24, false);
                kare.ReadPixels(new Rect(0, 0, genislik, yukseklik), 0, 0);
                File.WriteAllBytes("Logs/NisaGorsel/" + ad + ".png", kare.EncodeToPNG());
            }
            finally
            {
                if (ui)
                {
                    ui.renderMode = RenderMode.ScreenSpaceOverlay;
                    ui.worldCamera = null;
                }
                kamera.targetTexture = eskiHedef;
                RenderTexture.active = onceki;
                RenderTexture.ReleaseTemporary(hedef);
                if (kare) Object.Destroy(kare);
            }
        }
    }
}
