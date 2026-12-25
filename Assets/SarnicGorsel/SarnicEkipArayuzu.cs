using CisternHorror;
using CisternHorror.KorkuArayuz;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Sarnic.Gorsel
{
    using GameEvents = CisternHorror.GameEvents;
    public sealed class SarnicEkipArayuzu : MonoBehaviour
    {
        [SerializeField] GameObject acilis;
        [SerializeField] GameObject ayarlarPrefab;
        [SerializeField] GameObject sonucPrefab;
        [SerializeField] GameObject nasilPrefab;
        [SerializeField] Sprite logo;
        [SerializeField] Sprite panel;
        [SerializeField] Sprite menuArkaPlani;
        [SerializeField] Sprite sonucArkaPlani;
        [SerializeField] bool oynanisHazir;

        static readonly Color Fildisi = new(.95f, .89f, .78f);
        static readonly Color Altin = new(.9f, .69f, .44f);
        GameObject ayarlar, sonuc, nasil;
        TMP_Text ses, sonucBolum, sonucRekor;
        HorrorUI controller;
        Button basla, tekrar;
        TMP_Text zamanYazisi;
        int sonSure = -2;

        internal void Bagla(HorrorUI ui)
        {
            controller = ui;
            var kok = ui.transform.Find("HorrorCanvas");
            var menu = kok.Find("Menu");
            var duraklat = kok.Find("Pause");
            var olum = kok.Find("Death");
            var hud = kok.Find("HUD");
            var canvas = kok.GetComponent<Canvas>();
            canvas.sortingOrder = 70;
            kok.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            ArkaPlan(menu, menuArkaPlani, .93f);
            ArkaPlan(olum, sonucArkaPlani, .77f);
            var baslik = menu.Find("Title").GetComponent<TMP_Text>();
            if (logo)
            {
                baslik.enabled = false;
                var resim = new GameObject("Sarnıç logosu", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                resim.transform.SetParent(baslik.transform, false);
                resim.rectTransform.anchorMin = new Vector2(.06f, .15f);
                resim.rectTransform.anchorMax = new Vector2(.94f, .85f);
                resim.rectTransform.offsetMin = resim.rectTransform.offsetMax = Vector2.zero;
                resim.sprite = logo;
                resim.preserveAspect = true;
                resim.raycastTarget = false;
            }
            var alt = menu.Find("Subtitle").GetComponent<TMP_Text>();
            alt.text = "Rotayı hatırla ve çıkışa ulaş.";
            olum.Find("Title").GetComponent<TMP_Text>().color = Fildisi;
            foreach (var button in kok.GetComponentsInChildren<Button>(true)) PanelUygula(button);
            var hudPanel = new GameObject("NisaHudPanel", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            hudPanel.transform.SetParent(hud, false);
            hudPanel.transform.SetAsFirstSibling();
            hudPanel.raycastTarget = false;
            PanelUygula(hudPanel, new Color(.72f, .69f, .73f, .9f));
            var kutu = hudPanel.rectTransform;
            kutu.anchorMin = kutu.anchorMax = new Vector2(0, 1);
            kutu.pivot = new Vector2(0, 1);
            kutu.anchoredPosition = new Vector2(32, -34);
            kutu.sizeDelta = new Vector2(382, 103);
            var bolum = hud.Find("Level").GetComponent<TMP_Text>();
            var bolumKutusu = bolum.rectTransform;
            bolumKutusu.SetParent(kutu, false);
            bolumKutusu.anchorMin = Vector2.zero;
            bolumKutusu.anchorMax = Vector2.one;
            bolumKutusu.pivot = Vector2.one * .5f;
            bolumKutusu.offsetMin = new Vector2(70, 19);
            bolumKutusu.offsetMax = new Vector2(-70, -19);
            bolum.alignment = TextAlignmentOptions.Midline;
            bolum.textWrappingMode = TextWrappingModes.NoWrap;
            SarnicTerminalYazi.Boyut(bolum, 22, 45);
            bolum.color = Fildisi;
            var suPaneli = hud.Find("WaterBar").GetComponent<Image>();
            suPaneli.rectTransform.sizeDelta = new Vector2(29, 575);
            suPaneli.color = new Color(.06f, .10f, .14f, .77f);
            SarnicTerminalYazi.Boyut(suPaneli.transform.Find("Label").GetComponent<TMP_Text>(), 20, 29);
            if (GameManager.Instance)
            {
                zamanYazisi = Instantiate(bolum, hud, false);
                zamanYazisi.name = "Sure";
                zamanYazisi.alignment = TextAlignmentOptions.Center;
                var zaman = zamanYazisi.rectTransform;
                zaman.anchorMin = zaman.anchorMax = zaman.pivot = new Vector2(.5f, 1);
                zaman.anchoredPosition = new Vector2(0, -36);
                zaman.sizeDelta = new Vector2(156, 84);
            }

            basla = menu.Find("StartButton").GetComponent<Button>();
            tekrar = olum.Find("RetryButton").GetComponent<Button>();
            OynanisHazir(oynanisHazir, alt);
            ((RectTransform)basla.transform).anchoredPosition = new Vector2(0, -235);
            var menuAyar = KopyaDugme(basla, menu, "Ayarlar", "AYARLAR", AyarlariAc);
            var rect = (RectTransform)menuAyar.transform;
            rect.anchoredPosition += Vector2.down * 160;
            var pauseSes = duraklat.Find("SoundButton").GetComponent<Button>();
            var pauseAyar = KopyaDugme(pauseSes, duraklat, "Ayarlar", "AYARLAR", AyarlariAc);
            pauseSes.gameObject.SetActive(false);
            pauseAyar.transform.SetSiblingIndex(pauseSes.transform.GetSiblingIndex());

            ayarlar = Instantiate(ayarlarPrefab, transform);
            ayarlar.SetActive(false);
            ayarlar.GetComponent<Canvas>().sortingOrder = 90;
            var panelKoku = ayarlar.transform.Find("GuvenliAlan/SesAyarlari");
            for (int i = 0; i < panelKoku.childCount; i++) panelKoku.GetChild(i).gameObject.SetActive(false);
            var sesButonu = KopyaDugme(pauseSes, panelKoku, "Ses", "", SesiDegistir);
            ((RectTransform)sesButonu.transform).anchoredPosition = Vector2.zero;
            ses = sesButonu.GetComponentInChildren<TMP_Text>(true);
            ayarlar.transform.Find("GuvenliAlan/Geri").GetComponent<Button>().onClick
                .AddListener(() => ayarlar.SetActive(false));

            if (nasilPrefab)
            {
                nasil = Instantiate(nasilPrefab, transform);
                nasil.SetActive(false);
                nasil.GetComponent<Canvas>().sortingOrder = 90;
                var yardim = KopyaDugme(basla, menu, "NasilOynanir", "NASIL OYNANIR", () => nasil.SetActive(true));
                ((RectTransform)yardim.transform).anchoredPosition += Vector2.down * 320;
                var yardimEtiketi = yardim.GetComponentInChildren<TMP_Text>();
                yardimEtiketi.margin = new Vector4(18, 0, 18, 0);
                SarnicTerminalYazi.Boyut(yardimEtiketi, 24, 50);
                nasil.transform.Find("GuvenliAlan/Geri").GetComponent<Button>().onClick.AddListener(() => nasil.SetActive(false));
            }

            sonuc = Instantiate(sonucPrefab, transform);
            sonuc.SetActive(false);
            sonuc.GetComponent<Canvas>().sortingOrder = 85;
            var alan = sonuc.transform.Find("GuvenliAlan");
            sonucBolum = alan.Find("Sonuclar/Bolum/BolumDegeri").GetComponent<TMP_Text>();
            sonucRekor = alan.Find("Sonuclar/Rekor/RekorDegeri").GetComponent<TMP_Text>();
            alan.Find("Sonuclar/Sure").gameObject.SetActive(false);
            var rekorAlani = (RectTransform)sonucRekor.transform.parent;
            rekorAlani.anchoredPosition = new Vector2(0, 15);
            rekorAlani.sizeDelta = new Vector2(730, 98);
            SarnicTerminalYazi.Boyut(sonucRekor, 32, 51);
            var sonraki = alan.Find("Sonraki").GetComponent<Button>();
            sonraki.gameObject.SetActive(GameManager.Instance != null);
            sonraki.onClick.AddListener(GameEvents.RaiseNextLevelRequested);
            alan.Find("AnaMenu").GetComponent<Button>().onClick.AddListener(ui.ReturnToMenu);

            if (acilis) acilis.GetComponent<Canvas>().sortingOrder = 95;
        }

        public void OynanisHazir(bool hazir) => OynanisHazir(hazir,
            controller ? controller.transform.Find("HorrorCanvas/Menu/Subtitle").GetComponent<TMP_Text>() : null);

        void OynanisHazir(bool hazir, TMP_Text alt)
        {
            oynanisHazir = hazir;
            if (basla) basla.interactable = hazir;
            if (tekrar) tekrar.interactable = hazir;
            if (alt) alt.text = hazir ? "Rotayı hatırla ve çıkışa ulaş." : "Bölüm oynanışı henüz bağlı değil.";
        }

        void OnEnable()
        {
            GameEvents.LevelStarted += BolumBasladi;
            GameEvents.LevelCompleted += SonucuGoster;
            GameEvents.ReturnToMenuRequested += KatmanlariKapat;
        }

        void OnDisable()
        {
            GameEvents.LevelStarted -= BolumBasladi;
            GameEvents.LevelCompleted -= SonucuGoster;
            GameEvents.ReturnToMenuRequested -= KatmanlariKapat;
        }

        void BolumBasladi(int _) => KatmanlariKapat();
        void KatmanlariKapat()
        {
            if (ayarlar) ayarlar.SetActive(false);
            if (sonuc) sonuc.SetActive(false);
            if (nasil) nasil.SetActive(false);
        }

        void SonucuGoster(int bolum)
        {
            if (!sonuc) return;
            sonucBolum.text = "BÖLÜM " + bolum;
            int rekor = GameManager.Instance ? GameManager.BestLevel : HorrorProgress.BestLevel;
            sonucRekor.text = "EN İYİ BÖLÜM  " + rekor;
            sonuc.SetActive(true);
        }

        void Update()
        {
            if (!zamanYazisi || !GameManager.Instance) return;
            var oyun = GameManager.Instance;
            int sure = !oyun.water.Running || oyun.CurrentLevel == null ? -1 : Mathf.CeilToInt(oyun.water.SecondsLeft);
            if (sure == sonSure) return;
            sonSure = sure;
            zamanYazisi.text = sure < 0 ? "—" : $"{sure / 60:00}:{sure % 60:00}";
        }

        void AyarlariAc()
        {
            SesEtiketiniYenile();
            ayarlar.SetActive(true);
            ayarlar.transform.SetAsLastSibling();
        }

        void SesiDegistir()
        {
            controller.ToggleSound();
            SesEtiketiniYenile();
        }

        void SesEtiketiniYenile() => ses.text = HorrorProgress.Muted ? "SES: KAPALI" : "SES: AÇIK";

        void PanelUygula(Button button)
        {
            if (!button.GetComponent<SarnicDokunus>()) button.gameObject.AddComponent<SarnicDokunus>();
            var image = button.GetComponent<Image>();
            PanelUygula(image, new Color(.88f, .77f, .71f));
            var outline = button.GetComponent<Outline>();
            if (outline) outline.enabled = false;
            var etiket = button.GetComponentInChildren<TMP_Text>(true);
            if (!string.IsNullOrEmpty(etiket.text))
            {
                etiket.alignment = TextAlignmentOptions.Midline;
                etiket.textWrappingMode = TextWrappingModes.NoWrap;
                etiket.rectTransform.offsetMin = new Vector2(88, 21);
                etiket.rectTransform.offsetMax = new Vector2(-88, -21);
                SarnicTerminalYazi.Boyut(etiket, 24, 55);
            }
            var renkler = button.colors;
            renkler.highlightedColor = Fildisi;
            renkler.pressedColor = Altin;
            button.colors = renkler;
        }

        void PanelUygula(Image image, Color renk)
        {
            image.sprite = panel;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = .25f;
            image.color = renk;
        }

        static void ArkaPlan(Transform grup, Sprite sprite, float opaklik)
        {
            var arka = grup.Find("Background").GetComponent<Image>();
            arka.sprite = sprite;
            arka.color = new Color(.72f, .68f, .75f, opaklik);
            var oran = arka.gameObject.AddComponent<AspectRatioFitter>();
            oran.aspectRatio = 9 / 16f;
            oran.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }

        static Button KopyaDugme(Button kaynak, Transform parent, string ad, string metin, UnityEngine.Events.UnityAction tikla)
        {
            var dugme = Instantiate(kaynak, parent, false);
            dugme.name = ad;
            dugme.onClick = new Button.ButtonClickedEvent();
            dugme.onClick.AddListener(tikla);
            dugme.GetComponentInChildren<TMP_Text>(true).text = metin;
            dugme.interactable = true;
            dugme.gameObject.SetActive(true);
            return dugme;
        }
    }
}
