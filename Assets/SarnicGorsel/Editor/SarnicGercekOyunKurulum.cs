using CisternHorror;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        public static void GercekOyunuBaglaVeDogrula()
        {
            var sahne = EditorSceneManager.OpenScene(SahneYolu + "SampleScene.unity");
            var ekip = Object.FindAnyObjectByType<SarnicEkipSahnesi>();
            var arayuz = ekip.GetComponent<SarnicEkipArayuzu>();
            if (!Object.FindAnyObjectByType<GameManager>())
            {
                var oyun = Ekle(ekip);
                BayrakAta(arayuz, "oynanisHazir", true);
                BayrakAta(ekip, "klavyeProvasi", false);
                EditorSceneManager.MarkSceneDirty(sahne);
                EditorSceneManager.SaveScene(sahne);
                Debug.Log("[OYUN] Başlangıç sahnesi ekip oynanışına bağlandı: " + oyun.name);
            }
            AssetDatabase.SaveAssets();
            EditorApplication.delayCall += NisaGorselDogrulama.GercekOyunuCalistir;
        }

        static GameManager Ekle(SarnicEkipSahnesi ekip)
        {
            var kamera = Camera.main;
            kamera.orthographic = true;
            kamera.orthographicSize = 8;
            var piksel = kamera.gameObject.AddComponent<PixelPerfectCamera>();
            piksel.assetsPPU = 32;
            piksel.refResolutionX = 288;
            piksel.refResolutionY = 512;
            piksel.cropFrame = PixelPerfectCamera.CropFrame.StretchFill;
            piksel.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
            var takip = kamera.gameObject.AddComponent<CameraFollow>();
            takip.fitWidth = false;
            takip.positionPixelsPerUnit = 32;
            var kararma = kamera.gameObject.AddComponent<ScreenFader>();
            if (!kamera.TryGetComponent<AudioListener>(out _)) kamera.gameObject.AddComponent<AudioListener>();

            var kok = new GameObject("Gerçek Oynanış");
            var oyun = kok.AddComponent<GameManager>();
            oyun.startOnPlay = false;
            oyun.cameraFollow = takip;
            oyun.fader = kararma;
            oyun.darkness = kok.AddComponent<DarknessController>();
            oyun.darkness.usePlaceholderOverlay = false;
            oyun.water = kok.AddComponent<WaterController>();
            oyun.water.usePlaceholderWater = false;
            oyun.builder = kok.AddComponent<LevelBuilder>();
            var tas = Kaynak("TasDuvar").GetComponentInChildren<SpriteRenderer>().sharedMaterial;
            oyun.builder.tilePrefab = OyunTusu(tas);
            oyun.builder.startPlatformPrefab = Kaynak("BaslangicPlatformu");
            oyun.builder.exitPrefab = OyunCikisi();
            oyun.builder.columnPrefab = Kaynak("Sutun");
            oyun.builder.columnOffset = 3.47f;
            oyun.builder.columnSpacing = 1.75f;
            oyun.builder.columnEveryRows = 3;
            oyun.builder.tileSize = new Vector2(1.25f, 1.25f);
            oyun.builder.minDistanceToTiles = 1.25f;
            string[] renkler = { "Kirmizi", "Yesil", "Mavi", "Sari", "Mor" };
            oyun.builder.colorSprites = Dortlu(renkler, "0");
            oyun.builder.colorTints = new[] { Color.white, Color.white, Color.white, Color.white, Color.white };

            var oyuncu = new GameObject("Oyuncu") { tag = "Player" };
            oyun.player = oyuncu.AddComponent<PlayerController>();
            var karakter = Kopya(GorselPrefab("Fenerci"), oyuncu.transform, Vector3.zero, Quaternion.identity)
                .GetComponent<SarnicKarakterGorseli>();
            karakter.gameObject.SetActive(false);
            var atmosfer = Object.FindAnyObjectByType<SarnicAtmosfer>();
            if (!atmosfer)
            {
                var global = Object.FindAnyObjectByType<Light2D>();
                atmosfer = global.gameObject.AddComponent<SarnicAtmosfer>();
            }
            var gecis = Kopya(GorselPrefab("GorselGecis"), null, Vector3.zero, Quaternion.identity)
                .GetComponent<SarnicGorselGecis>();
            Ata(ekip, "gecis", gecis);
            Ata(ekip, "karakter", karakter);
            kok.AddComponent<OynanisKoprusu>();
            var yankilar = new GameObject("Oynanış Su Yankıları").AddComponent<SarnicSuYankisi>();
            BayrakAta(yankilar, "ekipOlaylari", true);
            Ata(yankilar, "sprite", SinematikSprite("SuHalkasi"));
            Ata(yankilar, "suMalzemesi", Kaynak("SuDalgasi").GetComponent<SpriteRenderer>().sharedMaterial);
            Ata(yankilar, "karakter", karakter);

            var bag = kok.AddComponent<SarnicOyunGorselleri>();
            Ata(bag, "oyun", oyun);
            Ata(bag, "atmosfer", atmosfer);
            Ata(bag, "karakter", karakter);
            Ata(bag, "gecis", gecis);
            Ata(bag, "yankilar", yankilar);
            Ata(bag, "tasMalzemesi", tas);
            Ata(bag, "dalga", Kaynak("SuDalgasi"));
            Ata(bag, "mum", Kaynak("Mum"));
            Ata(bag, "sis", Kaynak("Sis"));
            Ata(bag, "cikisPlatformu", Kaynak("CikisPlatformu"));
            DiziAta(bag, "suKarolari", Dortlu(new[] { "Su0", "Su1", "Su2" }, ""));
            DiziAta(bag, "duvarKarolari", Dortlu(new[] { "Duvar0", "Duvar1", "Duvar2", "Duvar3" }, ""));
            DiziAta(bag, "basilmis", Dortlu(renkler, "1"));
            DiziAta(bag, "batmis", Dortlu(renkler, "2"));
            DiziAta(bag, "nisler", SinematikSprite("BronzAdak"), SinematikSprite("KokluParmaklik"),
                SinematikSprite("KirikHeykel"), SinematikSprite("PasliZincir"));
            return oyun;
        }

        static Sprite[] Dortlu(string[] adlar, string ek)
        {
            var sonuc = new Sprite[adlar.Length];
            for (int i = 0; i < sonuc.Length; i++)
                sonuc[i] = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/GotikTaslak/" + adlar[i] + ek + ".png");
            return sonuc;
        }

        static Tile OyunTusu(Material tas)
        {
            const string yol = PrefabYolu + "OyunTusu.prefab";
            var kok = new GameObject("OyunTusu", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Tile));
            var resim = kok.GetComponent<SpriteRenderer>();
            resim.sharedMaterial = tas;
            resim.sortingOrder = 3;
            var kutu = kok.GetComponent<BoxCollider2D>();
            kutu.size = new Vector2(1.22f, 1.22f);
            kutu.isTrigger = true;
            var prefab = PrefabUtility.SaveAsPrefabAsset(kok, yol);
            Object.DestroyImmediate(kok);
            return prefab.GetComponent<Tile>();
        }

        static ExitDoor OyunCikisi()
        {
            const string yol = PrefabYolu + "OyunCikisi.prefab";
            var kok = new GameObject("OyunCikisi", typeof(BoxCollider2D), typeof(ExitDoor), typeof(SarnicCikisKadraj));
            var kutu = kok.GetComponent<BoxCollider2D>();
            kutu.size = new Vector2(2.6f, 2.35f);
            kutu.isTrigger = true;
            var kapi = Kopya(Kaynak("GotikCikis"), kok.transform, new Vector3(0, .66f), Quaternion.identity);
            var yansima = Kopya(Kaynak("KapiYansimasi"), kok.transform, new Vector3(0, -2.24f), Quaternion.identity);
            kapi.SetActive(false);
            yansima.SetActive(false);
            DiziAta(kok.GetComponent<SarnicCikisKadraj>(), "cikisGorselleri", kapi, yansima);
            var prefab = PrefabUtility.SaveAsPrefabAsset(kok, yol);
            Object.DestroyImmediate(kok);
            return prefab.GetComponent<ExitDoor>();
        }
    }
}
