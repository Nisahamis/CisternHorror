using System;
using System.Collections;
using System.Linq;
using CisternHorror.KorkuArayuz;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using Ortak = CisternHorror.GameEvents;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselDogrulama
    {
        static IEnumerator Duzlestir(IEnumerator adim)
        {
            try
            {
                while (adim.MoveNext())
                {
                    if (adim.Current is IEnumerator alt)
                    {
                        var akis = Duzlestir(alt);
                        try { while (akis.MoveNext()) yield return akis.Current; }
                        finally { (akis as IDisposable)?.Dispose(); }
                    }
                    else yield return adim.Current;
                }
            }
            finally { (adim as IDisposable)?.Dispose(); }
        }

        static IEnumerator BekleKosul(Func<bool> kosul, float sure, string ad)
        {
            float son = Time.realtimeSinceStartup + sure;
            while (!kosul() && Time.realtimeSinceStartup < son) yield return null;
            Dogrula(kosul(), ad);
        }

        static Tile Dogru(GameManager gm, int satir) => gm.builder.Rows[satir][gm.CurrentLevel.rows[satir].safeIndex];
        static Tile Yanlis(GameManager gm, int satir) => gm.builder.Rows[satir].First(t => !t.IsSafe && !t.IsSunk);

        static IEnumerator Dokun(GameManager gm, Vector3 hedef, Touchscreen testCihazi = null)
        {
            var kamera = Camera.main;
            Vector3 ekran = default;
            yield return BekleKosul(() =>
            {
                ekran = kamera.WorldToScreenPoint(hedef);
                return kamera.pixelRect.Contains(ekran) && ekran.z > 0 && !gm.player.IsJumping;
            }, 3, $"Sonraki hedef kadrajda, bölüm {gm.LevelNumber} satır {gm.CurrentRow + 1}");
            if (testCihazi != null)
            {
                InputSystem.QueueStateEvent(testCihazi, new TouchState
                {
                    touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Began, position = ekran
                });
                float son = Time.realtimeSinceStartup + 2;
                while (!gm.player.IsJumping && Time.realtimeSinceStartup < son) yield return null;
                if (!gm.player.IsJumping)
                {
                    var carpisanlar = Physics2D.OverlapCircleAll(hedef, .6f);
                    throw new InvalidOperationException($"Dokunma zıplamayı başlatmadı. Konum: {hedef}, durum: {testCihazi.primaryTouch.phase.ReadValue()}, giriş: {gm.player.InputEnabled}, satır: {gm.player.CurrentRow}, collider: {string.Join(", ", carpisanlar.Select(c => c.name))}");
                }
                Debug.Log("[OYUN] Input System dokunması zıplamayı başlattı.");
                InputSystem.QueueStateEvent(testCihazi, new TouchState
                {
                    touchId = 1, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = ekran
                });
            }
            else Dogrula(gm.player.TryMoveAtScreenPoint(ekran), $"Ekran koordinatından hedef seçildi: {gm.CurrentRow + 1}");
            yield return BekleKosul(() => !gm.player.IsJumping, 3, "Zıplama tamamlandı.");
        }

        static IEnumerator GercekOyun()
        {
            string[] anahtarlar = { "Sarnic_BestLevel", "CisternHorror.BestLevel", "CisternHorror.Muted" };
            int?[] kayitlar = anahtarlar.Select(k => PlayerPrefs.HasKey(k) ? (int?)PlayerPrefs.GetInt(k) : null).ToArray();
            float ses = AudioListener.volume;
            float kareSuresi = Time.captureDeltaTime;
            bool arkaPlandaCalis = Application.runInBackground;
            var editorGirdisi = InputSystem.settings.editorInputBehaviorInPlayMode;
            var arkaPlanGirdisi = InputSystem.settings.backgroundBehavior;
            Touchscreen ekran = null;
            Action<Tile> parlama = null;
            Action<CisternHorror.DeathCause, Vector3> olumOlayi = null;
            try
            {
                Application.runInBackground = true;
                Time.captureDeltaTime = 1f / 30f;
                yield return BekleKosul(() => GameManager.Instance && HorrorUI.Instance, 5, "Gerçek oyun ve ekip UI çalışıyor.");
                var oyun = GameManager.Instance;
                var arayuz = HorrorUI.Instance.transform.Find("HorrorCanvas");
                var ekip = Bul<SarnicEkipArayuzu>();
                var acilis = GameObject.Find("Acilis");
                Dogrula(oyun.State == GameState.Menu && oyun.CurrentLevel == null &&
                    !Bul<HorrorTestKeys>() && !Bul<DebugHUD>() && !Bul<MonsterPresencePlaceholder>(),
                    "Açılış ve gerçek menü bekliyor; prova bileşenleri yok.");
                Temel();
                oyun.randomSeed = false;
                oyun.fixedSeed = 60214;
                int parlayan = 0;
                parlama = t => { if (t.IsSafe) parlayan++; };
                Sarnic.GameEvents.SafeTileRevealed += parlama;

                acilis.transform.Find("GuvenliAlan/Basla").GetComponent<Button>().onClick.Invoke();
                yield return BekleKosul(() => !acilis.activeSelf, 2, "Açılıştan ana menüye geçildi.");
                var basla = arayuz.Find("Menu/StartButton").GetComponent<Button>();
                Dogrula(basla.interactable, "Başla düğmesi hazır.");
                Time.timeScale = 3;
                basla.onClick.Invoke();
                yield return BekleKosul(() => oyun.State == GameState.Playing, 30, "Rota gösterildi; gerçek oynanış başladı.");
                Dogrula(parlayan == oyun.builder.Rows.Count, "Rota gösteriminde her güvenli tuş bir kez parladı.");
                Dogrula(oyun.water.Running && oyun.water.Level < .10f, "Su süre sayacı sıfırdan başladı.");
                Temel();
                var gozYuvalari = oyun.builder.LevelRoot.GetComponentsInChildren<SarnicGozYuvasi>();
                Dogrula(gozYuvalari.Any(y => y.KonumTuru == SarnicGozYuvasi.Ortam.Su) &&
                    gozYuvalari.Any(y => y.KonumTuru == SarnicGozYuvasi.Ortam.SutunArkasi),
                    "Üretilen sahnede su ve sütun arkası göz yuvaları var.");
                var ilkVeri = oyun.CurrentLevel;
                var ilkTus = Dogru(oyun, 0);

                arayuz.Find("HUD/PauseButton").GetComponent<Button>().onClick.Invoke();
                Dogrula(oyun.State == GameState.Paused && Time.timeScale == 0 &&
                    !oyun.player.TryMoveTowards(ilkTus.transform.position), "Duraklatma suyu ve girişi durduruyor.");
                arayuz.Find("Pause/ResumeButton").GetComponent<Button>().onClick.Invoke();
                Dogrula(oyun.State == GameState.Playing && Time.timeScale == 1, "Devam gerçek oynanışı sürdürdü.");
                Time.timeScale = 3;

                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                ekran = InputSystem.AddDevice<Touchscreen>();
                yield return Dokun(oyun, ilkTus.transform.position, ekran);
                Dogrula(oyun.CurrentRow == 0 && oyun.builder.Rows[0].Where(t => !t.IsSafe).All(t => t.IsSunk),
                    "Doğru dokunma satırı geçti ve diğer platformlar battı.");
                var dalgaOncesi = oyun.water.Level;
                yield return Dokun(oyun, Yanlis(oyun, 1).transform.position);
                yield return BekleKosul(() => oyun.State == GameState.Playing && oyun.CurrentRow == 0 &&
                    oyun.water.Level > dalgaOncesi + .15f, 4, "İlk yanlış suyu yükseltti ve karakteri güvenli tuşa döndürdü.");
                var sis = Bul<SarnicGorselGecis>().transform.Find("IlkYanlisSis").GetComponent<CanvasGroup>();
                yield return BekleKosul(() => sis.alpha > .55f, 1.5f, "İlk yanlış sisi görünür.");
                yield return Dokun(oyun, Dogru(oyun, 1).transform.position);
                CisternHorror.DeathCause? neden = null;
                olumOlayi = (d, _) => neden = d;
                Ortak.PlayerDied += olumOlayi;
                yield return Dokun(oyun, Yanlis(oyun, 2).transform.position);
                Dogrula(oyun.State == GameState.Dead && neden == CisternHorror.DeathCause.SecondMistake,
                    "İkinci yanlış arkadan canavar ölümünü tetikledi.");
                yield return BekleKosul(() => arayuz.Find("Death").GetComponent<CanvasGroup>().alpha > .9f, 4,
                    "Canavar saldırısından sonra ölüm ekranı açıldı.");
                arayuz.Find("Death/RetryButton").GetComponent<Button>().onClick.Invoke();
                yield return BekleKosul(() => oyun.State == GameState.Playing && oyun.Attempt == 2, 3,
                    "Tekrar Dene aynı bölümde yeni deneme açtı.");
                Dogrula(oyun.CurrentLevel == ilkVeri && Dogru(oyun, 0) == ilkTus &&
                    oyun.builder.Rows.SelectMany(r => r).All(t => !t.IsSunk),
                    "Seed, rota, tuş örnekleri ve konumlar korundu.");

                neden = null;
                yield return BekleKosul(() => oyun.State == GameState.Dead, 10, "Giriş olmadan süre doldu.");
                Dogrula(neden == CisternHorror.DeathCause.Drowned, "Süre dolunca sudan çıkan canavar ölümü tetiklendi.");
                yield return BekleKosul(() => arayuz.Find("Death").GetComponent<CanvasGroup>().alpha > .9f, 4,
                    "Su ölümünden sonra yeniden deneme ekranı açıldı.");
                arayuz.Find("Death/RetryButton").GetComponent<Button>().onClick.Invoke();
                yield return BekleKosul(() => oyun.State == GameState.Playing && oyun.Attempt == 3, 3, "Su ölümü de aynı parkura döndü.");

                bool ikili = false, uclu = false, duz = false, donus = false;
                for (int level = 1; level <= 7; level++)
                {
                    yield return BekleKosul(() => oyun.LevelNumber == level && oyun.State == GameState.Playing, 25,
                        $"Bölüm {level} ve kamera rotası oynanabilir.");
                    var veriler = oyun.CurrentLevel;
                    Dogrula(Bul<SarnicAtmosfer>().tema == (SarnicAtmosfer.Tema)((level - 1) % 3),
                        $"Bölüm {level} atmosferi bağlandı.");
                    var tusAlanlari = oyun.builder.Rows.SelectMany(r => r)
                        .Select(t => t.GetComponent<SpriteRenderer>().bounds).ToArray();
                    var dekor = oyun.builder.LevelRoot.GetComponentsInChildren<SpriteRenderer>().Where(r =>
                        r.transform.GetComponentInParent<SarnicDuvarAksani>() ||
                        r.transform.name.StartsWith("Sutun") || r.transform.name.StartsWith("Mum"));
                    Dogrula(dekor.All(d => tusAlanlari.All(t => !t.Intersects(d.bounds))),
                        $"Bölüm {level} dekoru oynanabilir tuşları örtmüyor.");
                    ikili |= veriler.rows.Any(r => r.Count == 2);
                    uclu |= veriler.rows.Any(r => r.Count == 3);
                    duz |= veriler.turns == 0;
                    donus |= veriler.turns > 0;
                    if (level == 7)
                    {
                        oyun.water.Running = false;
                        var yuvalar = oyun.builder.LevelRoot.GetComponentsInChildren<SarnicGozYuvasi>();
                        yield return BekleKosul(() =>
                        {
                            var goz = GameObject.Find("MonsterEyes");
                            return goz && yuvalar.Any(y => y.transform.position == goz.transform.position) &&
                                goz.GetComponent<SpriteRenderer>().color.a > .5f;
                        }, 20, "Normal oynanışta rastgele gözler bir parkur yuvasında belirdi.");
                        oyun.water.Running = true;
                        Cek("GercekOyun_ZorParkur", Camera.main, 1080, 1920);
                    }
                    for (int row = 0; row < oyun.builder.Rows.Count; row++)
                        yield return Dokun(oyun, Dogru(oyun, row).transform.position);
                    yield return Dokun(oyun, oyun.builder.Exit.LandingPosition);
                    var sonuc = ekip.transform.Find("BolumTamamlamaRekor(Clone)");
                    Dogrula(oyun.State == GameState.LevelComplete && sonuc.gameObject.activeSelf && GameManager.BestLevel >= level,
                        $"Bölüm {level} tamamlandı; sonuç ve rekor bağlı.");
                    if (level < 7) sonuc.Find("GuvenliAlan/Sonraki").GetComponent<Button>().onClick.Invoke();
                }
                Dogrula(ikili && uclu && duz && donus, "Yedi gerçek bölümde ikili/üçlü, düz/dönüşlü parkurlar tamamlandı.");
                for (int level = 1; level <= 20; level++)
                    for (int seed = 0; seed < 32; seed++)
                    {
                        var veri = LevelGenerator.Generate(level, seed, oyun.difficulty);
                        if (veri.rows.Count != oyun.difficulty.RowsFor(level) ||
                            veri.rows.Any(r => r.safeIndex < 0 || r.safeIndex >= r.Count || r.Count is not (2 or 3)))
                            throw new InvalidOperationException("Üretilen rota geçersiz.");
                    }
                Debug.Log("[OYUN] 640 seed/bölüm örneğinde güvenli rota yapısı doğrulandı.");
                ekip.transform.Find("BolumTamamlamaRekor(Clone)/GuvenliAlan/AnaMenu").GetComponent<Button>().onClick.Invoke();
                Dogrula(oyun.State == GameState.Menu && oyun.CurrentLevel == null && !oyun.water.Running,
                    "Ana menüye dönüş parkuru ve su sayacını durdurdu.");
            }
            finally
            {
                if (parlama != null) Sarnic.GameEvents.SafeTileRevealed -= parlama;
                if (olumOlayi != null) Ortak.PlayerDied -= olumOlayi;
                if (ekran != null && ekran.added) InputSystem.RemoveDevice(ekran);
                InputSystem.settings.editorInputBehaviorInPlayMode = editorGirdisi;
                InputSystem.settings.backgroundBehavior = arkaPlanGirdisi;
                for (int i = 0; i < anahtarlar.Length; i++)
                    if (kayitlar[i].HasValue) PlayerPrefs.SetInt(anahtarlar[i], kayitlar[i].Value);
                    else PlayerPrefs.DeleteKey(anahtarlar[i]);
                PlayerPrefs.Save();
                Time.timeScale = 1;
                Time.captureDeltaTime = kareSuresi;
                Application.runInBackground = arkaPlandaCalis;
                AudioListener.volume = ses;
            }
        }

    }
}
