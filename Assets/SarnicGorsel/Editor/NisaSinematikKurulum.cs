using TMPro;
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.U2D;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        const string SinematikYol = "Assets/Sprites/NisaRevizyon/";

        public static void SinematikGuncelleVeDogrula()
        {
            SinematikSpriteHazirla();
            PrefablariIsle();
            ModulleriIsle();
            SahneleriIsle();
            AssetDatabase.SaveAssets();
            EditorApplication.delayCall += NisaGorselDogrulama.Calistir;
        }

        static void SinematikSpriteHazirla()
        {
            foreach (string dosya in Directory.GetFiles(SinematikYol, "*.png"))
            {
                var yol = dosya.Replace('\\', '/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(yol);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 32;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>("Assets/Sprites/NisaVekil.spriteatlas");
            var klasor = AssetDatabase.LoadAssetAtPath<DefaultAsset>(SinematikYol.TrimEnd('/'));
            if (!atlas.GetPackables().Contains(klasor))
            {
                atlas.Add(new Object[] { klasor });
                EditorUtility.SetDirty(atlas);
            }
        }

        static Sprite SinematikSprite(string ad) => AssetDatabase.LoadAssetAtPath<Sprite>(SinematikYol + ad + ".png");

        static void PrefablariIsle()
        {
            PrefabiDuzenle(PrefabYolu + "Fenerci.prefab", kok =>
            {
                Ata(kok.GetComponent<SarnicKarakterGorseli>(), "cizim", kok.transform.Find("Cizim"));
                var isik = kok.transform.Find("ElIsigi").GetComponent<Light2D>();
                isik.pointLightInnerRadius = .25f;
                isik.pointLightOuterRadius = 1.72f;
                isik.color = new Color(1, .64f, .36f);
            });
            if (!GorselPrefab("NasilOynanir")) OynanisKartiniOlustur();
            foreach (string ad in Ekranlar)
                PrefabiDuzenle(PrefabYolu + ad + ".prefab", kok =>
                {
                    foreach (var dugme in kok.GetComponentsInChildren<Button>(true))
                        if (!dugme.GetComponent<SarnicDokunus>()) dugme.gameObject.AddComponent<SarnicDokunus>();
                    if (ad is "Acilis" or "AnaMenu") LogoAta(kok.transform.Find("GuvenliAlan/BaslikAlani"));
                    if (ad == "Acilis") KapagiCanlandir(kok);
                    if (ad is not ("Acilis" or "OyunHUD") && !kok.GetComponent<SarnicKatmanBelirme>())
                        kok.AddComponent<SarnicKatmanBelirme>();
                });
        }

        static void PrefabiDuzenle(string yol, Action<GameObject> islem)
        {
            var icerik = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                islem(icerik);
                PrefabUtility.SaveAsPrefabAsset(icerik, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(icerik); }
        }

        static void LogoAta(Transform alan)
        {
            if (alan.Find("SarnicLogo")) return;
            alan.Find("Baslik").gameObject.SetActive(false);
            var rect = Kutu("SarnicLogo", alan, Vector2.one * .5f, Vector2.zero, new Vector2(855, 250));
            var logo = Imge(rect, new Color(1, .96f, .89f));
            logo.sprite = SinematikSprite("SarnicLogo");
            logo.preserveAspect = true;
        }

        static void KapagiCanlandir(GameObject kok)
        {
            var arka = kok.transform.Find("ArkaPlan").GetComponent<Image>();
            arka.color = new Color(.98f, .97f, .95f);
            if (kok.TryGetComponent<SarnicKapakHareketi>(out _)) return;
            var golge = kok.transform.Find("KapakGolgeleri").GetComponent<Image>();
            golge.color = new Color(.06f, .04f, .10f, .13f);
            var sis = KatmanSprite(kok.transform, "Kapak Sisi", "KapakPus", new Vector2(0, -290), new Vector2(1296, 515));
            var su = KatmanSprite(kok.transform, "Kapak Su Yankısı", "SuHalkasi", new Vector2(55, -490), new Vector2(320, 102));
            var goz = KatmanSprite(kok.transform, "Uzaktaki Gözler", "KapakGoz", new Vector2(-190, 135), new Vector2(108, 38));
            goz.color = Color.clear;
            var guvenli = kok.transform.Find("GuvenliAlan");
            guvenli.SetAsLastSibling();
            var perde = Katman(kok.transform, "Açılış Kararması", Color.black);
            var hareket = kok.AddComponent<SarnicKapakHareketi>();
            Ata(hareket, "arkaPlan", arka.rectTransform);
            Ata(hareket, "sis", sis);
            Ata(hareket, "goz", goz);
            Ata(hareket, "su", su);
            Ata(hareket, "perde", perde);
            var dokunYazisi = guvenli.Find("Durum/AltBaslik").GetComponent<TMP_Text>();
            KapakYazisiniYerlestir(dokunYazisi);
            Ata(hareket, "dokunYazisi", dokunYazisi);
        }

        static Image KatmanSprite(Transform parent, string ad, string sprite, Vector2 yer, Vector2 boyut)
        {
            var imge = Imge(Kutu(ad, parent, Vector2.one * .5f, yer, boyut), Color.white);
            imge.sprite = SinematikSprite(sprite);
            return imge;
        }

        static void OynanisKartiniOlustur()
        {
            var kok = Ekran("NasilOynanir", "Menu", out var alan);
            Baslik(alan, "NASIL OYNANIR", null, 510, 76);
            var pano = Pano(alan, "RotaKarti", -53, 880, 770);
            var adimlar = new[]
            {
                ("ROTAYI İZLE", "Parlayan platformların sırasını hatırla.", "Sari"),
                ("AYNI SIRAYI TAKİP ET", "Renklerle birlikte taş işaretlerini izle.", "Mavi"),
                ("ÇIKIŞA ULAŞ", "Su yükselirken yanlış adımlardan kaçın.", "Mor")
            };
            for (int i = 0; i < adimlar.Length; i++)
            {
                var adim = adimlar[i];
                float y = 234 - i * 220;
                var isaret = Imge(Satir(pano, "Platform" + i, y, 90, 90, -303), Color.white);
                isaret.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/GotikTaslak/" + adim.Item3 + "0.png");
                var baslik = Yazi("Adım", Satir(pano, "Adim" + i, y + 37, 557, 58, 61), adim.Item1, 39, Altin, true);
                baslik.alignment = TextAlignmentOptions.Left;
                var bilgi = Yazi("Açıklama", Satir(pano, "Bilgi" + i, y - 37, 555, 93, 61), adim.Item2, 37, Fildisi);
                bilgi.alignment = TextAlignmentOptions.Left;
            }
            Dugme(alan, "Geri", "GERİ", -610);
            Kaydet(kok);
        }

        static void ModulleriIsle()
        {
            foreach (string modul in new[] { "DuzKoridor", "SagDonus", "SolDonus" })
                PrefabiDuzenle("Assets/Prefabs/Sarnic/" + modul + ".prefab", kok =>
                {
                    var yer = kok.transform;
                    if (yer.Find("Duvar Nişleri")) return;
                    var aksanlar = Nokta("Duvar Nişleri", yer, Vector3.zero);
                    bool duz = modul == "DuzKoridor";
                    DuvarAksani(aksanlar, new Vector3(-3.85f, duz ? 1.38f : .95f, 0), false);
                    if (duz) DuvarAksani(aksanlar, new Vector3(3.85f, 5.82f, 0), true);
                });
        }

        static void DuvarAksani(Transform parent, Vector3 yer, bool varyasyon)
        {
            var kok = Nokta("Niş Kabartması", parent, yer);
            var cizim = kok.gameObject.AddComponent<SpriteRenderer>();
            cizim.sharedMaterial = Kaynak("TasDuvar").GetComponentInChildren<SpriteRenderer>().sharedMaterial;
            cizim.sortingOrder = 5;
            cizim.flipX = varyasyon;
            var aksan = kok.gameObject.AddComponent<SarnicDuvarAksani>();
            Ata(aksan, "eski", SinematikSprite(varyasyon ? "PasliZincir" : "BronzAdak"));
            Ata(aksan, "unutulmus", SinematikSprite("KokluParmaklik"));
            Ata(aksan, "lanetli", SinematikSprite(varyasyon ? "PasliZincir" : "KirikHeykel"));
            cizim.sprite = SinematikSprite(varyasyon ? "PasliZincir" : "BronzAdak");
        }

        static void SahneleriIsle()
        {
            foreach (string ad in new[] { "OrtamTest", "NisaParkurTest", "NisaEkipTest", "NisaEkranTest", "SampleScene" })
            {
                var sahne = EditorSceneManager.OpenScene(SahneYolu + ad + ".unity");
                var ekip = Object.FindAnyObjectByType<SarnicEkipArayuzu>();
                if (ekip)
                {
                    Ata(ekip, "logo", SinematikSprite("SarnicLogo"));
                    Ata(ekip, "nasilPrefab", GorselPrefab("NasilOynanir"));
                }
                var prova = Object.FindAnyObjectByType<NisaEkranProva>();
                if (prova)
                {
                    var ser = new SerializedObject(prova);
                    var alan = ser.FindProperty("ekranlar");
                    if (alan.arraySize < Ekranlar.Length)
                    {
                        var rehber = Kopya(GorselPrefab("NasilOynanir"), null, Vector3.zero, Quaternion.identity);
                        rehber.SetActive(false);
                        alan.arraySize = Ekranlar.Length;
                        alan.GetArrayElementAtIndex(Ekranlar.Length - 1).objectReferenceValue = rehber;
                        ser.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
                if (ad is "OrtamTest" or "NisaParkurTest" or "NisaEkipTest")
                    SuAmbiyansi(ad, ekip != null);
                if (ad == "OrtamTest") OrtamSuyunuHizala();
                if (ad is "NisaParkurTest" or "NisaEkipTest") BolgeselIsiklar();
                if (ad == "OrtamTest" && !GameObject.Find("Sarnıç Kabartmaları"))
                {
                    var kok = new GameObject("Sarnıç Kabartmaları").transform;
                    DuvarAksani(kok, new Vector3(-3.38f, 2.45f), false);
                    DuvarAksani(kok, new Vector3(4.35f, 6.30f), true);
                    DuvarAksani(kok, new Vector3(-3.38f, 46.85f), true);
                }
                EditorSceneManager.SaveScene(sahne);
            }
        }

        static void SuAmbiyansi(string ad, bool ekip)
        {
            var cizim = Object.FindAnyObjectByType<SarnicSuYankisi>();
            bool yeni = !cizim;
            if (yeni) cizim = new GameObject("Su Yankıları").AddComponent<SarnicSuYankisi>();
            Ata(cizim, "sprite", SinematikSprite("SuHalkasi"));
            Ata(cizim, "karakter", Object.FindAnyObjectByType<SarnicKarakterGorseli>());
            Ata(cizim, "suMalzemesi", Kaynak("SuDalgasi").GetComponent<SpriteRenderer>().sharedMaterial);
            BayrakAta(cizim, "ekipOlaylari", ekip);
            float x = ad == "OrtamTest" ? .5f : 0;
            if (!cizim.transform.Find("Derinlik Gölgesi"))
            {
                var konum = Nokta("Derinlik Gölgesi", cizim.transform, new Vector3(x + 2.13f, 7.21f));
                var golge = konum.gameObject.AddComponent<SpriteRenderer>();
                golge.sprite = SinematikSprite("DerinlikGolgesi");
                golge.sharedMaterial = Kaynak("SuDalgasi").GetComponent<SpriteRenderer>().sharedMaterial;
                golge.sortingOrder = 1;
                golge.color = new Color(.56f, .74f, .81f, .65f);
            }
            if (!yeni) return;
            DiziAta(cizim, "damlaNoktalari",
                Nokta("Sol damla", cizim.transform, new Vector3(x - 2.55f, 6.34f)),
                Nokta("Sağ damla", cizim.transform, new Vector3(x + 2.55f, 3.21f)),
                Nokta("Üst damla", cizim.transform, new Vector3(x + 1.71f, 9.58f)));
        }

        static void OrtamSuyunuHizala()
        {
            foreach (var resim in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude))
            {
                if (!resim.sprite || resim.transform.rotation == Quaternion.identity) continue;
                bool karo = resim.sprite.name is "Su0" or "Su1" or "Su2";
                bool dalga = resim.TryGetComponent<SarnicEfekt>(out var efekt) && efekt.tur == SarnicEfekt.Tur.Dalga;
                if (!karo && !dalga) continue;
                var kupa = resim.transform;
                if (Mathf.Abs(kupa.right.x) < .5f)
                {
                    Vector3 olcek = kupa.localScale;
                    float oran = resim.sprite.rect.width / resim.sprite.rect.height;
                    kupa.localScale = new Vector3(olcek.y / oran, olcek.x * oran, olcek.z);
                }
                kupa.rotation = Quaternion.identity;
                PrefabUtility.RecordPrefabInstancePropertyModifications(kupa);
            }
        }

        static void BolgeselIsiklar()
        {
            if (GameObject.Find("Ara Kadraj Işıkları")) return;
            var kok = new GameObject("Ara Kadraj Işıkları").transform;
            Kopya(Kaynak("Mum"), kok, new Vector3(-3.75f, 15.50f), Quaternion.identity);
            Kopya(Kaynak("Mum"), kok, new Vector3(20.75f, 35.25f), Quaternion.identity);
            Kopya(Kaynak("Sis"), kok, new Vector3(-2.9f, 22.8f), Quaternion.identity);
            Kopya(Kaynak("Sis"), kok, new Vector3(13.9f, 30.1f), Quaternion.identity);
        }
    }
}
