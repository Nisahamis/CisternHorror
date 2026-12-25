using System;
using System.Collections;
using System.Linq;
using CisternHorror.KorkuArayuz;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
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

        static void YazilariDogrula(Transform kok)
        {
            Canvas.ForceUpdateCanvases();
            foreach (var yazi in kok.GetComponentsInChildren<TMP_Text>())
            {
                if (!yazi.isActiveAndEnabled || string.IsNullOrEmpty(yazi.text)) continue;
                yazi.ForceMeshUpdate();
                Vector2 olcu = yazi.GetRenderedValues(true);
                Vector2 kutu = yazi.rectTransform.rect.size - new Vector2(
                    yazi.margin.x + yazi.margin.z, yazi.margin.y + yazi.margin.w);
                if (!yazi.enableAutoSizing || olcu.x > kutu.x + 2 || olcu.y > kutu.y + 2)
                    throw new InvalidOperationException($"Yazı kutusuna sığmadı: {yazi.name} ({yazi.text}), {olcu} / {kutu}");
            }
        }

        static void EkranaDokun(Touchscreen cihaz, Vector2 konum, UnityEngine.InputSystem.TouchPhase asama) =>
            InputSystem.QueueStateEvent(cihaz, new TouchState { touchId = 1, position = konum, phase = asama });

        static void BolumKutusuDogrula(Transform hud, int bolum)
        {
            var cerceve = hud.Find("NisaHudPanel");
            var yazi = cerceve.Find("Level").GetComponent<TMP_Text>();
            YazilariDogrula(cerceve);
            Vector3 merkez = yazi.textBounds.center;
            Dogrula(yazi.text == $"BÖLÜM {bolum}" && Mathf.Abs(merkez.x) < 8 && Mathf.Abs(merkez.y) < 3,
                $"BÖLÜM {bolum} yazısı çerçevenin merkezinde ve kutuya sığıyor.");
        }

        static IEnumerator RotaTemposunuDogrula(GameManager oyun)
        {
            var hud = HorrorUI.Instance.transform.Find("HorrorCanvas/HUD");
            float hiz = oyun.previewDurationScale;
            float sans = oyun.previewScareSlotChance;
            Action<bool> basladi = null;
            Action<Tile> parladi = null;
            try
            {
                oyun.previewScareSlotChance = 0;
                foreach (int bolum in new[] { 1, 10 })
                {
                    var sureler = new float[2];
                    for (int deneme = 0; deneme < sureler.Length; deneme++)
                    {
                        float baslangic = -1;
                        int sira = 0;
                        Tile onceki = null;
                        basladi = _ => baslangic = Time.time;
                        parladi = tus =>
                        {
                            if (tus.Row != sira++ || !tus.IsSafe || !tus.IsFlashing ||
                                (onceki && onceki.IsFlashing) || oyun.player.InputEnabled || oyun.water.Running)
                                throw new InvalidOperationException("Rota parlamaları sırayla ve ayrı ayrı gösterilmeli.");
                            onceki = tus;
                        };
                        Sarnic.GameEvents.RoutePreviewStarted += basladi;
                        Sarnic.GameEvents.SafeTileRevealed += parladi;
                        oyun.previewDurationScale = deneme == 0 ? 1 : hiz;
                        oyun.StartLevel(bolum);
                        BolumKutusuDogrula(hud, bolum);
                        yield return BekleKosul(() => oyun.State == GameState.Playing, 25,
                            $"Bölüm {bolum}, tempo {oyun.previewDurationScale:F2}: rota tamamlandı.");
                        Dogrula(baslangic >= 0 && sira == oyun.builder.Rows.Count &&
                            oyun.player.InputEnabled && oyun.water.Running, "Her doğru tuş ayrı parladı; giriş ve su rotadan sonra açıldı.");
                        sureler[deneme] = Time.time - baslangic;
                        Sarnic.GameEvents.RoutePreviewStarted -= basladi;
                        Sarnic.GameEvents.SafeTileRevealed -= parladi;
                    }
                    float azalma = 1 - sureler[1] / sureler[0];
                    Dogrula(azalma is >= .30f and <= .40f,
                        $"Bölüm {bolum} rota süresi: {sureler[0]:F2} sn → {sureler[1]:F2} sn, azalma %{azalma * 100:F1}.");
                }
                oyun.StartLevel(100);
                BolumKutusuDogrula(hud, 100);
            }
            finally
            {
                if (basladi != null) Sarnic.GameEvents.RoutePreviewStarted -= basladi;
                if (parladi != null) Sarnic.GameEvents.SafeTileRevealed -= parladi;
                oyun.previewDurationScale = hiz;
                oyun.previewScareSlotChance = sans;
            }
        }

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
                EkranaDokun(testCihazi, ekran, UnityEngine.InputSystem.TouchPhase.Began);
                float son = Time.realtimeSinceStartup + 2;
                while (!gm.player.IsJumping && Time.realtimeSinceStartup < son) yield return null;
                if (!gm.player.IsJumping)
                {
                    var carpisanlar = Physics2D.OverlapCircleAll(hedef, .6f);
                    throw new InvalidOperationException($"Dokunma zıplamayı başlatmadı. Konum: {hedef}, durum: {testCihazi.primaryTouch.phase.ReadValue()}, giriş: {gm.player.InputEnabled}, satır: {gm.player.CurrentRow}, collider: {string.Join(", ", carpisanlar.Select(c => c.name))}");
                }
                Debug.Log("[OYUN] Input System dokunması zıplamayı başlattı.");
                EkranaDokun(testCihazi, ekran, UnityEngine.InputSystem.TouchPhase.Ended);
            }
            else Dogrula(gm.player.TryMoveAtScreenPoint(ekran), $"Ekran koordinatından hedef seçildi: {gm.CurrentRow + 1}");
            yield return BekleKosul(() => !gm.player.IsJumping, 3, "Zıplama tamamlandı.");
        }

        static IEnumerator GercekOyun()
        {
            const string testOneki = "Nisa_PlayMode_";
            const string rekorAnahtari = testOneki + "Sarnic_BestLevel";
            const string kayitAnahtari = testOneki + "Sarnic_CurrentLevel";
            string oncekiOnek = GameManager.EditorSavePrefix;
            float ses = AudioListener.volume;
            float kareSuresi = Time.captureDeltaTime;
            bool arkaPlandaCalis = Application.runInBackground;
            var editorGirdisi = InputSystem.settings.editorInputBehaviorInPlayMode;
            var arkaPlanGirdisi = InputSystem.settings.backgroundBehavior;
            Touchscreen ekran = null;
            Action<Tile> parlama = null;
            Action<CisternHorror.DeathCause, Vector3> olumOlayi = null;
            Action<bool> rotaBasladi = null;
            Action rotaBitti = null;
            try
            {
                Application.runInBackground = true;
                Time.captureDeltaTime = 1f / 30f;
                GameManager.EditorSavePrefix = testOneki;
                PlayerPrefs.DeleteKey(kayitAnahtari);
                PlayerPrefs.DeleteKey(rekorAnahtari);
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

                var ipucu = acilis.transform.Find("GuvenliAlan/Durum/AltBaslik").GetComponent<TMP_Text>();
                Dogrula(!acilis.GetComponentInChildren<Button>() && ipucu.text == "Dokun ve başla" &&
                    ipucu.font.HasCharacters("ÇçĞğİıÖöŞşÜü"), "Kapakta düğme yok, Türkçe glifler var.");
                var basla = arayuz.Find("Menu/StartButton").GetComponent<Button>();
                var baslaKonumu = Vector2.zero;
                var isabetler = new System.Collections.Generic.List<RaycastResult>();
                yield return BekleKosul(() =>
                {
                    if (Screen.height <= Screen.width || !EventSystem.current) return false;
                    Canvas.ForceUpdateCanvases();
                    baslaKonumu = RectTransformUtility.WorldToScreenPoint(null, basla.transform.position);
                    isabetler.Clear();
                    EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
                        { position = baslaKonumu }, isabetler);
                    return isabetler.Count > 0 && isabetler[0].gameObject.transform.IsChildOf(acilis.transform);
                }, 8, "Portre kadrajı hazır ve dokunuşu açılış karşılıyor.");
                YazilariDogrula(acilis.transform);
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                ekran = InputSystem.AddDevice<Touchscreen>();
                Debug.Log($"[OYUN] Açılış testi kadrajı: {Screen.width}×{Screen.height}.");
                EkranaDokun(ekran, baslaKonumu, UnityEngine.InputSystem.TouchPhase.Began);
                float girdiSonu = Time.realtimeSinceStartup + 2;
                while (ekran.primaryTouch.phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.Began &&
                    Time.realtimeSinceStartup < girdiSonu) yield return null;
                if (ekran.primaryTouch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    int basmaKaresi = Time.frameCount;
                    while (Time.frameCount <= basmaKaresi + 1) yield return null;
                    EkranaDokun(ekran, baslaKonumu, UnityEngine.InputSystem.TouchPhase.Ended);
                }
                else
                {
                    // Bazı Editor Game View profilleri sanal Touchscreen olayını Player Loop'a iletmez.
                    // Kadraj ve tıklama hedefi için aynı EventSystem sonucunu kullan.
                    InputSystem.RemoveDevice(ekran);
                    ekran = null;
                    ExecuteEvents.ExecuteHierarchy(isabetler[0].gameObject,
                        new PointerEventData(EventSystem.current) { position = baslaKonumu },
                        ExecuteEvents.pointerClickHandler);
                    Debug.Log("[OYUN] Game View kapak dokunuşu UI olay sistemiyle sınandı.");
                }
                yield return BekleKosul(() => !acilis.activeSelf, 4, "Açılıştan ana menüye geçildi.");
                Dogrula(basla.interactable && oyun.State == GameState.Menu,
                    "Alttaki Başla düğmesinin üzerindeki kapak dokunuşu oyunu başlatmadı.");
                YazilariDogrula(arayuz.Find("Menu"));
                Dogrula(!arayuz.Find("Menu/Best"), "Ana menüde rekor etiketi yok.");
                arayuz.Find("Menu/Ayarlar").GetComponent<Button>().onClick.Invoke();
                yield return null;
                YazilariDogrula(ekip.transform.Find("Ayarlar(Clone)"));
                ekip.transform.Find("Ayarlar(Clone)/GuvenliAlan/Geri").GetComponent<Button>().onClick.Invoke();
                arayuz.Find("Menu/NasilOynanir").GetComponent<Button>().onClick.Invoke();
                yield return null;
                YazilariDogrula(ekip.transform.Find("NasilOynanir(Clone)"));
                ekip.transform.Find("NasilOynanir(Clone)/GuvenliAlan/Geri").GetComponent<Button>().onClick.Invoke();
                int rotaBaslangicSayisi = 0, rotaBitisSayisi = 0;
                var bolumYazisi = arayuz.Find("Banner").GetComponent<CanvasGroup>();
                rotaBasladi = _ =>
                {
                    if (bolumYazisi.alpha != 0 || oyun.player.InputEnabled || oyun.water.Running)
                        throw new InvalidOperationException("Rota açılış yazısı bitmeden veya kontroller açıkken başladı.");
                    rotaBaslangicSayisi++;
                };
                rotaBitti = () =>
                {
                    if (oyun.player.InputEnabled || oyun.water.Running)
                        throw new InvalidOperationException("Rota bitmeden su veya giriş açıldı.");
                    rotaBitisSayisi++;
                };
                Sarnic.GameEvents.RoutePreviewStarted += rotaBasladi;
                Sarnic.GameEvents.RoutePreviewEnded += rotaBitti;
                Time.timeScale = 3;
                basla.onClick.Invoke();
                Dogrula(oyun.State == GameState.LevelOpening && oyun.builder.Rows.Count > 0 &&
                    !oyun.player.InputEnabled && !oyun.water.Running, "Bölüm yazısından önce parkur kuruldu.");
                yield return BekleKosul(() => bolumYazisi.alpha > .55f, 2, "Bölüm başlangıç yazısı belirdi.");
                Dogrula(rotaBaslangicSayisi == 0 && bolumYazisi.alpha <= .81f,
                    "Başlangıç yazısı şeffaf ve rota gösteriminden ayrı.");
                YazilariDogrula(arayuz.Find("Banner"));
                YazilariDogrula(arayuz.Find("HUD"));
                var kisaKapi = oyun.builder.Exit.GetComponentInChildren<SpriteRenderer>();
                var kisaKadraj = Camera.main.WorldToViewportPoint(kisaKapi.bounds.center);
                Dogrula(kisaKapi.enabled && kisaKapi.gameObject.activeInHierarchy &&
                    kisaKadraj.x is > 0 and < 1 && kisaKadraj.y is > 0 and < 1,
                    "Kısa bölümün kapısı ilk yazı sırasında kadrajda ve etkin.");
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
                YazilariDogrula(arayuz.Find("Pause"));
                arayuz.Find("Pause/ResumeButton").GetComponent<Button>().onClick.Invoke();
                Dogrula(oyun.State == GameState.Playing && Time.timeScale == 1, "Devam gerçek oynanışı sürdürdü.");
                Time.timeScale = 3;

                var kalp1 = arayuz.Find("HUD/Heart0").GetComponent<Image>();
                var kalp2 = arayuz.Find("HUD/Heart1").GetComponent<Image>();
                Dogrula(kalp1.sprite && kalp1.color == kalp2.color && oyun.MistakesLeft == 2, "İki pixel kalp hazır.");
                yield return Dokun(oyun, ilkTus.transform.position, ekran);
                Dogrula(oyun.CurrentRow == 0 && oyun.builder.Rows[0].Where(t => !t.IsSafe).All(t => t.IsSunk),
                    "Doğru dokunma satırı geçti ve diğer platformlar battı.");
                var dalgaOncesi = oyun.water.Level;
                yield return Dokun(oyun, Yanlis(oyun, 1).transform.position);
                yield return BekleKosul(() => oyun.State == GameState.Playing && oyun.CurrentRow == 0 &&
                    oyun.water.Level > dalgaOncesi + .15f, 4, "İlk yanlış suyu yükseltti ve karakteri güvenli tuşa döndürdü.");
                var sis = Bul<SarnicGorselGecis>().transform.Find("IlkYanlisSis").GetComponent<CanvasGroup>();
                yield return BekleKosul(() => sis.alpha > .55f, 1.5f, "İlk yanlış sisi görünür.");
                Dogrula(kalp1.color != kalp2.color && oyun.MistakesLeft == 1, "İlk hata bir kalbi söndürdü.");
                yield return Dokun(oyun, Dogru(oyun, 1).transform.position);
                CisternHorror.DeathCause? neden = null;
                olumOlayi = (d, _) => neden = d;
                Ortak.PlayerDied += olumOlayi;
                yield return Dokun(oyun, Yanlis(oyun, 2).transform.position);
                Dogrula(oyun.State == GameState.Dead && neden == CisternHorror.DeathCause.SecondMistake,
                    "İkinci yanlış arkadan canavar ölümünü tetikledi.");
                Dogrula(kalp1.color == kalp2.color && oyun.MistakesLeft == 0, "İkinci hatada iki kalp de sönük.");
                yield return BekleKosul(() => arayuz.Find("Death").GetComponent<CanvasGroup>().alpha > .9f, 4,
                    "Canavar saldırısından sonra ölüm ekranı açıldı.");
                YazilariDogrula(arayuz.Find("Death"));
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
                    SpriteRenderer uzunKapi = null;
                    if (level == 7)
                    {
                        uzunKapi = oyun.builder.Exit.GetComponentInChildren<SpriteRenderer>();
                        var kadraj = Camera.main.WorldToViewportPoint(uzunKapi.bounds.center);
                        Dogrula(uzunKapi.enabled && uzunKapi.gameObject.activeInHierarchy &&
                            (kadraj.x < 0 || kadraj.x > 1 || kadraj.y < 0 || kadraj.y > 1),
                            "Uzun bölümün kapısı etkin ve başlangıç kadrajının dışında.");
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
                    if (uzunKapi)
                        yield return BekleKosul(() =>
                        {
                            var kadraj = Camera.main.WorldToViewportPoint(uzunKapi.bounds.center);
                            return kadraj.x is > 0 and < 1 && kadraj.y is > 0 and < 1;
                        }, 2, "Yaklaşıldığında uzun bölümün kapısı doğal olarak kadraja girdi.");
                    yield return Dokun(oyun, oyun.builder.Exit.LandingPosition);
                    var sonuc = ekip.transform.Find("BolumTamamlamaRekor(Clone)");
                    Dogrula(oyun.State == GameState.LevelComplete && sonuc.gameObject.activeSelf && GameManager.BestLevel >= level,
                        $"Bölüm {level} tamamlandı; sonuç ve rekor bağlı.");
                    YazilariDogrula(sonuc);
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
                Dogrula(rotaBaslangicSayisi == 7 && rotaBitisSayisi == 7,
                    "Yedi rota girişinin ve çıkışının tamamı sıralı.");
                var sonrakiKayit = PlayerPrefs.GetString(kayitAnahtari);
                Dogrula(JsonUtility.FromJson<LevelData>(sonrakiKayit).levelNumber == 8,
                    "Bölüm 7 tamamlanınca 8. bölümün parkuru kaydedildi.");
                ekip.transform.Find("BolumTamamlamaRekor(Clone)/GuvenliAlan/AnaMenu").GetComponent<Button>().onClick.Invoke();
                Dogrula(oyun.State == GameState.Menu && oyun.CurrentLevel == null && !oyun.water.Running,
                    "Ana menüye dönüş parkuru ve su sayacını durdurdu.");
                Sarnic.GameEvents.RoutePreviewStarted -= rotaBasladi;
                Sarnic.GameEvents.RoutePreviewEnded -= rotaBitti;
                basla.onClick.Invoke();
                Dogrula(oyun.LevelNumber == 8 && JsonUtility.ToJson(oyun.CurrentLevel) == sonrakiKayit,
                    "Menüde tekrar Başla aynı seed, rota ve 8. bölümle devam etti.");
                yield return BekleKosul(() => oyun.State == GameState.Playing, 25, "Kayıtlı bölümün rotası yeniden gösterildi.");
                yield return Dokun(oyun, Dogru(oyun, 0).transform.position);
                arayuz.Find("HUD/PauseButton").GetComponent<Button>().onClick.Invoke();
                arayuz.Find("Pause/PauseMenuButton").GetComponent<Button>().onClick.Invoke();
                basla.onClick.Invoke();
                Dogrula(oyun.LevelNumber == 8 && oyun.CurrentRow == -1 &&
                    JsonUtility.ToJson(oyun.CurrentLevel) == sonrakiKayit &&
                    Bul<SarnicAtmosfer>().tema == SarnicAtmosfer.Tema.Unutulmus,
                    "Bölüm ortasında menüye dönünce aynı rota ve atmosferle başlangıca dönüldü.");
                var yukleme = SceneManager.LoadSceneAsync("SampleScene");
                while (!yukleme.isDone) yield return null;
                var yeniOyun = GameManager.Instance;
                yeniOyun.StartGame();
                Dogrula(yeniOyun != oyun && yeniOyun.LevelNumber == 8 &&
                    JsonUtility.ToJson(yeniOyun.CurrentLevel) == sonrakiKayit,
                    "Sahne yeniden açıldığında yeni GameManager aynı bölümü disk kaydından yükledi.");
                GameObject.Find("Acilis").SetActive(false);
                Time.captureDeltaTime = 1f / 60f;
                yield return RotaTemposunuDogrula(yeniOyun);
            }
            finally
            {
                if (parlama != null) Sarnic.GameEvents.SafeTileRevealed -= parlama;
                if (olumOlayi != null) Ortak.PlayerDied -= olumOlayi;
                if (rotaBasladi != null) Sarnic.GameEvents.RoutePreviewStarted -= rotaBasladi;
                if (rotaBitti != null) Sarnic.GameEvents.RoutePreviewEnded -= rotaBitti;
                if (ekran != null && ekran.added) InputSystem.RemoveDevice(ekran);
                InputSystem.settings.editorInputBehaviorInPlayMode = editorGirdisi;
                InputSystem.settings.backgroundBehavior = arkaPlanGirdisi;
                GameManager.EditorSavePrefix = oncekiOnek;
                PlayerPrefs.DeleteKey(kayitAnahtari);
                PlayerPrefs.DeleteKey(rekorAnahtari);
                PlayerPrefs.Save();
                Time.timeScale = 1;
                Time.captureDeltaTime = kareSuresi;
                Application.runInBackground = arkaPlandaCalis;
                AudioListener.volume = ses;
            }
        }

    }
}
