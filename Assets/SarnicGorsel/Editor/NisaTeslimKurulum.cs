using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        public static void TeslimiGuncelleVeDogrula()
        {
            KarakterKadrajiniGuncelle();
            GozleriGuncelle();
            AcilisiGuncelle();
            var sahne = EditorSceneManager.OpenScene(SahneYolu + "NisaParkurTest.unity");
            var kamera = Object.FindAnyObjectByType<ParkurKadrajTesti>();
            kamera.ilkKadrajPayi = 5.5f;
            kamera.sonKadrajPayi = 6.5f;
            var konum = kamera.transform.position;
            konum.y = kamera.noktalar[0].position.y + kamera.ilkKadrajPayi;
            kamera.transform.position = konum;
            EditorSceneManager.SaveScene(sahne);
            AssetDatabase.SaveAssets();
            EditorApplication.delayCall += NisaGorselDogrulama.Calistir;
        }

        static void KarakterKadrajiniGuncelle()
        {
            string yol = PrefabYolu + "Fenerci.prefab";
            var fenerci = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                fenerci.transform.localScale = new Vector3(1.24f, 1.24f, 1);
                var elIsigi = fenerci.transform.Find("ElIsigi").GetComponent<Light2D>();
                elIsigi.intensity = .85f;
                elIsigi.pointLightOuterRadius = 1.55f;
                var animator = fenerci.GetComponent<Animator>();
                foreach (var klip in animator.runtimeAnimatorController.animationClips)
                    klip.SetCurve("ElIsigi", typeof(Light2D), "m_Intensity",
                        klip.name == "Olum"
                            ? AnimationCurve.Linear(0, .85f, 4 / klip.frameRate, 0)
                            : AnimationCurve.Constant(0, klip.length, .85f));
                PrefabUtility.SaveAsPrefabAsset(fenerci, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(fenerci); }
        }

        static void GozleriGuncelle()
        {
            string yol = PrefabYolu + "GozYuvalari.prefab";
            var yuvalar = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                for (int i = 0; i < yuvalar.transform.childCount; i++)
                {
                    var nesne = yuvalar.transform.GetChild(i).gameObject;
                    if (!nesne.TryGetComponent<SarnicGozYuvasi>(out var yuva))
                        yuva = nesne.AddComponent<SarnicGozYuvasi>();
                    var veri = new SerializedObject(yuva);
                    veri.FindProperty("ortam").enumValueIndex = i == 2 ? 1 : 0;
                    veri.FindProperty("olcek").floatValue = i == 2 ? .66f : .84f;
                    veri.ApplyModifiedPropertiesWithoutUndo();
                }
                PrefabUtility.SaveAsPrefabAsset(yuvalar, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(yuvalar); }
        }

        static void AcilisiGuncelle()
        {
            const string kapakYolu = VekilYolu + "KapakSarnic.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(kapakYolu);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            string yol = PrefabYolu + "Acilis.prefab";
            var acilis = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var arka = acilis.transform.Find("ArkaPlan").GetComponent<Image>();
                arka.sprite = Resim("KapakSarnic");
                arka.color = new Color(.63f, .66f, .72f);
                if (!acilis.transform.Find("KapakGolgeleri"))
                {
                    var golge = Kutu("KapakGolgeleri", acilis.transform, Vector2.one * .5f, Vector2.zero, Vector2.zero);
                    golge.SetSiblingIndex(1);
                    Esnet(golge);
                    Imge(golge, new Color(.07f, .06f, .12f, .30f));
                }
                PrefabUtility.SaveAsPrefabAsset(acilis, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(acilis); }

            var sahne = EditorSceneManager.OpenScene(SahneYolu + "SampleScene.unity");
            var kamera = Camera.main;
            kamera.backgroundColor = new Color(.035f, .036f, .055f);
            kamera.clearFlags = CameraClearFlags.SolidColor;
            if (!GameObject.Find("Acilis"))
                Kopya(GorselPrefab("Acilis"), null, Vector3.zero, Quaternion.identity);
            EditorSceneManager.SaveScene(sahne);
        }
    }
}
