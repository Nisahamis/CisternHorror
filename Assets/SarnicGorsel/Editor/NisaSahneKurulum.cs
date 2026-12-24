using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        static void ParkurSahnesi()
        {
            var ortam = EditorSceneManager.OpenScene(SahneYolu + "OrtamTest.unity");
            var yeni = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            var asilKamera = Object.FindAnyObjectByType<ParkurKadrajTesti>();
            var asilAtmosfer = Object.FindAnyObjectByType<SarnicAtmosfer>();
            var kamera = Object.Instantiate(asilKamera.gameObject).GetComponent<ParkurKadrajTesti>();
            // İki global ışığı aynı anda kayıt ettirmeden referans ayarını kopyala.
            asilAtmosfer.gameObject.SetActive(false);
            var atmosfer = Object.Instantiate(asilAtmosfer.gameObject).GetComponent<SarnicAtmosfer>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(kamera.gameObject, yeni);
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(atmosfer.gameObject, yeni);
            EditorSceneManager.CloseScene(ortam, true);
            UnityEngine.SceneManagement.SceneManager.SetActiveScene(yeni);
            atmosfer.gameObject.SetActive(true);
            kamera.name = "Parkur Kamerasi";
            atmosfer.name = "Parkur Atmosferi";

            var rotaninKoku = new GameObject("Moduler Parkur").transform;
            var iz = new GameObject("Kamera Noktalari").transform;
            var noktalar = new List<Transform> { Nokta("Baslangic", iz, Vector3.up) };
            SarnicModul sonModul = null;
            foreach (string parca in new[] { "DuzKoridor", "DuzKoridor", "DuzKoridor",
                         "SagDonus", "DuzKoridor", "SolDonus", "DuzKoridor", "DuzKoridor" })
            {
                Vector3 konum = sonModul ? sonModul.cikis.position : Vector3.zero;
                Quaternion rotasyon = sonModul ? sonModul.cikis.rotation : Quaternion.identity;
                var modul = Kopya(Kaynak(parca), rotaninKoku, konum, rotasyon).GetComponent<SarnicModul>();
                if (sonModul && !modul.Bagla(sonModul)) throw new System.InvalidOperationException(parca);
                if (parca != "DuzKoridor")
                    noktalar.Add(Nokta(parca + " Merkezi", iz, modul.giris.position + modul.giris.up * 4.5f));
                sonModul = modul;
                noktalar.Add(Nokta(parca + " Cikis", iz, sonModul.cikis.position));
            }
            Transform onceki = sonModul.cikis;
            var hedef = new GameObject("Takip Hedefi").transform;
            hedef.position = noktalar[0].position;
            kamera.hedef = hedef;
            kamera.noktalar = noktalar.ToArray();
            kamera.hiz = 8;
            kamera.transform.position = new Vector3(hedef.position.x, hedef.position.y, -10);
            var fenerci = Kopya(GorselPrefab("Fenerci"), hedef, hedef.position, Quaternion.identity)
                .GetComponent<SarnicKarakterGorseli>();
            PlatformSirasi(Kopya(Kaynak("BaslangicPlatformu"), rotaninKoku, new Vector3(0, 1, 0), Quaternion.identity));

            var cikisNoktasi = onceki.position - onceki.up * 1.6f;
            var cikis = Nokta("Cikis Kadraji", rotaninKoku, cikisNoktasi);
            var kapi = Kopya(Kaynak("GotikCikis"), cikis, cikisNoktasi, onceki.rotation);
            var yansima = Kopya(Kaynak("KapiYansimasi"), cikis, cikisNoktasi - onceki.up * 2.5f, onceki.rotation);
            PlatformSirasi(Kopya(Kaynak("CikisPlatformu"), rotaninKoku, cikisNoktasi - onceki.up, onceki.rotation));
            var cikisKadraji = cikis.gameObject.AddComponent<SarnicCikisKadraj>();
            Ata(cikisKadraji, "takipHedefi", hedef);
            DiziAta(cikisKadraji, "cikisGorselleri", kapi, yansima);
            kapi.SetActive(false);
            yansima.SetActive(false);

            TusVeGozPrefab();
            var ikili = Kopya(GorselPrefab("IkiTusYuvasi"), rotaninKoku, new Vector3(0, 4, 0), Quaternion.identity);
            var uclu = Kopya(GorselPrefab("UcTusYuvasi"), rotaninKoku, new Vector3(0, 6, 0), Quaternion.identity);
            var tuslar = new List<MekanikTusGorseli>();
            TuslariDiz(ikili.transform, tuslar, "TusSari", "TusMavi");
            TuslariDiz(uclu.transform, tuslar, "TusYesil", "TusKirmizi", "TusMor");
            var sutun = Kopya(Kaynak("Sutun"), rotaninKoku, new Vector3(3.65f, 5, 0), Quaternion.identity);
            var gozler = Kopya(GorselPrefab("GozYuvalari"), rotaninKoku, new Vector3(0, 5, 0), Quaternion.identity);
            gozler.transform.Find("SutunArkasi_Sira5").position = sutun.transform.position + new Vector3(-.28f, .32f, 0);
            Kopya(Kaynak("Mesale"), rotaninKoku, new Vector3(-3.6f, 6.25f, 0), Quaternion.identity);
            Kopya(Kaynak("Sis"), rotaninKoku, new Vector3(-3, 9, 0), Quaternion.identity);
            var su = Nokta("Yukselen Su Kenari", rotaninKoku, new Vector3(0, 1.5f, 0));
            for (int x = -2; x <= 2; x += 2)
                Kopya(Kaynak("SuDalgasi"), su, new Vector3(x, 1.5f, 0), Quaternion.identity);

            GecisPrefab();
            var gecis = Kopya(GorselPrefab("GorselGecis"), null, Vector3.zero, Quaternion.identity)
                .GetComponent<SarnicGorselGecis>();
            Ata(gecis, "atmosfer", atmosfer);
            Ata(gecis, "suYuzeyi", su);

            var prova = new GameObject("Gorsel Prova").AddComponent<NisaParkurProva>();
            Ata(prova, "kamera", kamera);
            Ata(prova, "karakter", fenerci);
            Ata(prova, "gecis", gecis);
            DiziAta(prova, "tuslar", tuslar.ToArray());
            EditorSceneManager.SaveScene(yeni, SahneYolu + "NisaParkurTest.unity");
        }

        static void PlatformSirasi(GameObject platform)
        {
            if (!platform.TryGetComponent<UnityEngine.Rendering.SortingGroup>(out var grup))
                grup = platform.AddComponent<UnityEngine.Rendering.SortingGroup>();
            grup.sortingOrder = 2;
        }

        public static void ParkuruGuncelleVeDogrula()
        {
            var sahne = EditorSceneManager.OpenScene(SahneYolu + "NisaParkurTest.unity");
            foreach (var modul in Object.FindObjectsByType<SarnicModul>(FindObjectsInactive.Exclude))
            {
                modul.SuyuHizala();
                foreach (var cizim in modul.SuKarolari())
                    UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(cizim.transform);
                foreach (var dalga in modul.SuDalgalari())
                    UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(dalga.transform);
            }
            PlatformSirasi(GameObject.Find("BaslangicPlatformu"));
            PlatformSirasi(GameObject.Find("CikisPlatformu"));
            EditorSceneManager.SaveScene(sahne);
            EditorApplication.delayCall += NisaGorselDogrulama.Calistir;
        }

        static void TusVeGozPrefab()
        {
            for (int adet = 2; adet <= 3; adet++)
            {
                var kok = new GameObject(adet == 2 ? "IkiTusYuvasi" : "UcTusYuvasi");
                for (int i = 0; i < adet; i++)
                    Nokta("Tus " + (i + 1), kok.transform, Vector3.right * ((i - (adet - 1) / 2f) * 1.75f));
                Kaydet(kok);
            }
            var gozler = new GameObject("GozYuvalari");
            Nokta("SuSol_Sira1", gozler.transform, new Vector3(-2.3f, .9f, 0));
            Nokta("SuSag_Sira1", gozler.transform, new Vector3(2.3f, .9f, 0));
            Nokta("SutunArkasi_Sira5", gozler.transform, new Vector3(-.28f, .32f, 0));
            Kaydet(gozler);
        }

        static void TuslariDiz(Transform yatak, List<MekanikTusGorseli> liste, params string[] renkler)
        {
            for (int i = 0; i < renkler.Length; i++)
            {
                var nokta = yatak.GetChild(i);
                var tus = Kopya(Kaynak(renkler[i]), nokta, nokta.position, nokta.rotation);
                liste.Add(tus.GetComponent<MekanikTusGorseli>());
            }
        }

        static void GecisPrefab()
        {
            var kok = Ekran("GorselGecis", null, out var guvenli);
            Object.DestroyImmediate(guvenli.gameObject);
            Object.DestroyImmediate(kok.GetComponent<UnityEngine.UI.GraphicRaycaster>());
            kok.GetComponent<Canvas>().sortingOrder = 100;
            var kotuSis = Katman(kok.transform, "IlkYanlisSis", Color.white, "YanlisSis");
            var siyah = Katman(kok.transform, "Kararma", Color.black);
            var gecis = kok.AddComponent<SarnicGorselGecis>();
            Ata(gecis, "kararma", siyah);
            Ata(gecis, "yanlisSis", kotuSis);
            Kaydet(kok);
        }

        static void ArayuzSahnesi()
        {
            var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kamera = new GameObject("UI Test Kamerasi").AddComponent<Camera>();
            kamera.backgroundColor = new Color(.03f, .05f, .08f);
            kamera.clearFlags = CameraClearFlags.SolidColor;
            kamera.transform.position = Vector3.back * 10;
            var olaylar = new GameObject("Test Event System");
            olaylar.AddComponent<EventSystem>();
            olaylar.AddComponent<InputSystemUIInputModule>();
            var prova = new GameObject("Ekran Prova").AddComponent<NisaEkranProva>();
            var ekranlar = new GameObject[Ekranlar.Length];
            for (int i = 0; i < Ekranlar.Length; i++)
            {
                ekranlar[i] = Kopya(GorselPrefab(Ekranlar[i]), null, Vector3.zero, Quaternion.identity);
                ekranlar[i].SetActive(i == 0);
            }
            DiziAta(prova, "ekranlar", ekranlar);
            EditorSceneManager.SaveScene(sahne, SahneYolu + "NisaEkranTest.unity");
        }
    }
}
