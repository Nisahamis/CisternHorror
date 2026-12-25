using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        public static void EkipSahneleriniKurVeDogrula()
        {
            var acilis = EditorSceneManager.OpenScene(SahneYolu + "SampleScene.unity");
            Hazirla(false, GameObject.Find("Acilis"));
            EditorSceneManager.SaveScene(acilis);

            const string ekipYolu = SahneYolu + "NisaEkipTest.unity";
            if (!File.Exists(ekipYolu))
            {
                var parkur = EditorSceneManager.OpenScene(SahneYolu + "NisaParkurTest.unity");
                EditorSceneManager.SaveScene(parkur, ekipYolu, true);
            }
            var ekip = EditorSceneManager.OpenScene(ekipYolu);
            Hazirla(true, null);
            var prova = Object.FindAnyObjectByType<NisaParkurProva>();
            if (prova) prova.enabled = false;
            var kamera = Object.FindAnyObjectByType<ParkurKadrajTesti>();
            kamera.otomatik = false;
            if (!kamera.GetComponent<AudioListener>()) kamera.gameObject.AddComponent<AudioListener>();
            EditorSceneManager.SaveScene(ekip);
            EditorApplication.delayCall += NisaGorselDogrulama.Calistir;
        }

        static void Hazirla(bool prova, GameObject acilis)
        {
            if (Object.FindAnyObjectByType<SarnicEkipSahnesi>()) return;
            var kok = new GameObject("Nisa Ekip Baglantisi");
            var arayuz = kok.AddComponent<SarnicEkipArayuzu>();
            Ata(arayuz, "acilis", acilis);
            Ata(arayuz, "ayarlarPrefab", GorselPrefab("Ayarlar"));
            Ata(arayuz, "sonucPrefab", GorselPrefab("BolumTamamlamaRekor"));
            Ata(arayuz, "panel", Resim("Panel"));
            Ata(arayuz, "menuArkaPlani", Resim("Menu"));
            Ata(arayuz, "sonucArkaPlani", Resim("Sonuc"));
            BayrakAta(arayuz, "oynanisHazir", prova);
            var ekip = kok.AddComponent<SarnicEkipSahnesi>();
            Ata(ekip, "arayuz", arayuz);
            BayrakAta(ekip, "klavyeProvasi", prova);
            if (!prova) return;
            Ata(ekip, "gecis", Object.FindAnyObjectByType<SarnicGorselGecis>());
            Ata(ekip, "karakter", Object.FindAnyObjectByType<SarnicKarakterGorseli>());
            DiziAta(ekip, "tuslar", Object.FindObjectsByType<MekanikTusGorseli>(FindObjectsInactive.Exclude));
        }

        static void BayrakAta(Object nesne, string ad, bool deger)
        {
            var veri = new SerializedObject(nesne);
            veri.FindProperty(ad).boolValue = deger;
            veri.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
