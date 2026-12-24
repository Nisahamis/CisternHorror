using UnityEngine;
using UnityEngine.UI;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        internal static readonly string[] Ekranlar =
        {
            "Acilis", "AnaMenu", "Ayarlar", "OyunHUD", "Duraklatma", "OlumTekrar", "BolumTamamlamaRekor", "NasilOynanir"
        };
        static readonly Color Fildisi = new(.95f, .89f, .78f);
        static readonly Color Soluk = new(.71f, .68f, .71f);
        static readonly Color Altin = new(.90f, .69f, .44f);
        static readonly Color Golge = new(.08f, .07f, .11f, .83f);

        static RectTransform Kutu(string ad, Transform parent, Vector2 cap, Vector2 konum, Vector2 boyut)
        {
            var kutu = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>();
            kutu.gameObject.layer = 5;
            kutu.SetParent(parent, false);
            kutu.anchorMin = kutu.anchorMax = cap;
            kutu.anchoredPosition = konum;
            kutu.sizeDelta = boyut;
            return kutu;
        }

        static void Esnet(RectTransform kutu, float pay = 0)
        {
            kutu.anchorMin = Vector2.zero;
            kutu.anchorMax = Vector2.one;
            kutu.offsetMin = Vector2.one * pay;
            kutu.offsetMax = -Vector2.one * pay;
        }

        static Image Imge(RectTransform kutu, Color renk, string sprite = null)
        {
            var imge = kutu.gameObject.AddComponent<Image>();
            imge.color = renk;
            imge.raycastTarget = false;
            if (sprite != null)
            {
                imge.sprite = Resim(sprite);
                if (sprite == "Panel")
                {
                    imge.type = Image.Type.Sliced;
                    imge.pixelsPerUnitMultiplier = .22f;
                }
                if (sprite == "Isaret") imge.preserveAspect = true;
            }
            return imge;
        }

        static Text Yazi(string ad, RectTransform parent, string metin, int boyut, Color renk, bool kalin = false)
        {
            var kutu = Kutu(ad, parent, Vector2.one * .5f, Vector2.zero, Vector2.zero);
            Esnet(kutu, 8);
            var text = kutu.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = metin;
            text.fontSize = boyut;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontStyle = kalin ? FontStyle.Bold : FontStyle.Normal;
            text.color = renk;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.RoundToInt(boyut * .85f);
            text.resizeTextMaxSize = boyut;
            text.raycastTarget = false;
            return text;
        }

        static RectTransform Satir(Transform parent, string ad, float y, float w, float h, float x = 0) =>
            Kutu(ad, parent, Vector2.one * .5f, new Vector2(x, y), new Vector2(w, h));

        static Button Dugme(Transform parent, string ad, string metin, float y, bool birincil = false)
        {
            var kutu = Satir(parent, ad, y, 744, 134);
            var resim = Imge(kutu, birincil ? new Color(1, .82f, .63f) : Color.white, "Panel");
            resim.raycastTarget = true;
            var dugme = kutu.gameObject.AddComponent<Button>();
            dugme.targetGraphic = resim;
            var renkler = dugme.colors;
            renkler.highlightedColor = new Color(1, .91f, .73f);
            renkler.pressedColor = new Color(.70f, .61f, .55f);
            dugme.colors = renkler;
            Yazi("Etiket", kutu, metin, 47, birincil ? Fildisi : Soluk, birincil);
            return dugme;
        }

        static RectTransform Pano(Transform parent, string ad, float y, float w, float h)
        {
            var kutu = Satir(parent, ad, y, w, h);
            Imge(kutu, Color.white, "Panel");
            return kutu;
        }

        static void Baslik(Transform root, string metin, string alt, float y, float boyut = 86)
        {
            Imge(Satir(root, "Arma", y + 160, 96, 96), Color.white, "Isaret");
            Yazi("Baslik", Satir(root, "BaslikAlani", y, 920, 180), metin, (int)boyut, Fildisi, true);
            Imge(Satir(root, "Yaldiz", y - 101, 260, 4), Altin);
            if (!string.IsNullOrEmpty(alt))
                Yazi("AltBaslik", Satir(root, "Durum", y - 167, 860, 100), alt, 44, Soluk);
        }

        static Slider Surgu(Transform parent, string ad, string etiket, float y, float baslangic)
        {
            var kutu = Satir(parent, ad, y, 744, 170);
            var yazi = Yazi("Etiket", Satir(kutu, "EtiketAlani", 48, 690, 64), etiket, 42, Fildisi);
            yazi.alignment = TextAnchor.MiddleLeft;
            var hit = Kutu("Surgu", kutu, Vector2.one * .5f, new Vector2(0, -36), new Vector2(690, 90));
            var hitImge = Imge(hit, Color.clear);
            hitImge.raycastTarget = true;
            var ray = Kutu("Iz", hit, Vector2.one * .5f, Vector2.zero, new Vector2(690, 12));
            Imge(ray, new Color(.22f, .20f, .28f));
            var dolum = Kutu("Dolum", ray, Vector2.one * .5f, Vector2.zero, Vector2.zero);
            Esnet(dolum);
            Imge(dolum, Altin);
            var kol = Kutu("Kol", hit, Vector2.one * .5f, Vector2.zero, new Vector2(62, 62));
            var isaret = Imge(kol, Color.white, "Isaret");
            var surgu = hit.gameObject.AddComponent<Slider>();
            surgu.fillRect = dolum;
            surgu.handleRect = kol;
            surgu.targetGraphic = isaret;
            surgu.SetValueWithoutNotify(baslangic);
            return surgu;
        }

        static GameObject Ekran(string ad, string arkaPlan, out RectTransform guvenli)
        {
            var kok = new GameObject(ad, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            kok.layer = 5;
            var canvas = kok.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = ad == "OyunHUD" ? 20 : 40;
            var scaler = kok.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            if (arkaPlan != null)
            {
                var arka = Kutu("ArkaPlan", kok.transform, Vector2.one * .5f, Vector2.zero, Vector2.zero);
                Esnet(arka);
                var gorsel = Imge(arka, arkaPlan == "" ? Golge : Color.white, arkaPlan == "" ? null : arkaPlan);
                gorsel.raycastTarget = true;
                if (arkaPlan != "")
                {
                    var oran = arka.gameObject.AddComponent<AspectRatioFitter>();
                    oran.aspectRatio = 9 / 16f;
                    oran.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                }
            }
            guvenli = Kutu("GuvenliAlan", kok.transform, Vector2.one * .5f, Vector2.zero, Vector2.zero);
            Esnet(guvenli);
            guvenli.gameObject.AddComponent<SarnicGuvenliAlan>();
            return kok;
        }

        static void EkranlariOlustur()
        {
            var kok = Ekran(Ekranlar[0], "Kapak", out var alan);
            Baslik(alan, "SARNIÇ", "Dokun ve başla", 320, 142);
            Dugme(alan, "Basla", "BAŞLA", -590, true);
            Kaydet(kok);

            kok = Ekran(Ekranlar[1], "Menu", out alan);
            Baslik(alan, "SARNIÇ", null, 360, 146);
            Dugme(alan, "Oyna", "OYNA", -210, true);
            Dugme(alan, "Ayarlar", "Ayarlar", -370);
            Dugme(alan, "Rekorlar", "Rekorlar", -530);
            Kaydet(kok);

            kok = Ekran(Ekranlar[2], "Menu", out alan);
            Baslik(alan, "AYARLAR", null, 502);
            var pano = Pano(alan, "SesAyarlari", -30, 850, 590);
            Surgu(pano, "Muzik", "Müzik", 170, .7f);
            Surgu(pano, "Efekt", "Ses efektleri", 0, .85f);
            Surgu(pano, "Ortam", "Ortam sesi", -170, .8f);
            Dugme(alan, "Geri", "Geri", -575);
            Kaydet(kok);

            kok = Ekran(Ekranlar[3], null, out alan);
            var ust = Kutu("UstSerit", alan, new Vector2(.5f, 1), new Vector2(0, -105), new Vector2(968, 146));
            Imge(ust, Color.white, "Panel");
            Yazi("BolumDegeri", Satir(ust, "Bolum", 0, 255, 108, -310), "BÖLÜM 01", 39, Fildisi, true);
            Yazi("SureDegeri", Satir(ust, "Sure", 0, 250, 108, 0), "00:00", 48, Altin, true);
            var duraklat = Satir(ust, "Duraklat", 0, 126, 116, 377);
            var duraklatImge = Imge(duraklat, Color.white, "Panel");
            duraklatImge.raycastTarget = true;
            duraklat.gameObject.AddComponent<Button>().targetGraphic = duraklatImge;
            Yazi("Etiket", duraklat, "Ⅱ", 52, Fildisi, true);
            var alt = Kutu("RotaDurumu", alan, new Vector2(.5f, 0), new Vector2(0, 106), new Vector2(600, 94));
            Imge(alt, Color.white, "Panel");
            Yazi("RotaDegeri", alt, "Rotayı izle", 38, Fildisi);
            Kaydet(kok);

            kok = Ekran(Ekranlar[4], "", out alan);
            pano = Pano(alan, "DuraklatmaPaneli", 0, 886, 1080);
            Baslik(pano, "DURAKLATILDI", null, 275, 75);
            Dugme(pano, "Devam", "DEVAM ET", 15, true);
            Dugme(pano, "Ayarlar", "Ayarlar", -145);
            Dugme(pano, "AnaMenu", "Ana menü", -305);
            Kaydet(kok);

            kok = Ekran(Ekranlar[5], "Sonuc", out alan);
            Baslik(alan, "SULARA GÖMÜLDÜN", "Bölüm sona erdi", 325, 68);
            Dugme(alan, "Tekrar", "TEKRAR DENE", -275, true);
            Dugme(alan, "AnaMenu", "Ana menü", -435);
            Kaydet(kok);

            kok = Ekran(Ekranlar[6], "Sonuc", out alan);
            Baslik(alan, "BÖLÜM TAMAMLANDI", null, 440, 69);
            pano = Pano(alan, "Sonuclar", -10, 842, 468);
            Yazi("BolumDegeri", Satir(pano, "Bolum", 147, 730, 70), "BÖLÜM 01", 42, Altin, true);
            Yazi("SureDegeri", Satir(pano, "Sure", 35, 730, 121), "00:42", 94, Fildisi, true);
            Imge(Satir(pano, "Ayirici", -54, 584, 3), new Color(.48f, .37f, .36f));
            Yazi("RekorDegeri", Satir(pano, "Rekor", -133, 730, 82), "REKOR  00:42", 43, Soluk, true);
            Dugme(alan, "Sonraki", "SONRAKİ BÖLÜM", -388, true);
            Dugme(alan, "AnaMenu", "Ana menü", -548);
            Kaydet(kok);
        }

        static CanvasGroup Katman(Transform kok, string ad, Color renk, string resim = null)
        {
            var rect = Kutu(ad, kok, Vector2.one * .5f, Vector2.zero, Vector2.zero);
            Esnet(rect);
            Imge(rect, renk, resim);
            var grup = rect.gameObject.AddComponent<CanvasGroup>();
            grup.alpha = 0;
            grup.blocksRaycasts = false;
            grup.interactable = false;
            return grup;
        }
    }
}
