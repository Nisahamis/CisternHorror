using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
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
        internal const string PrefabYolu = "Assets/Prefabs/NisaGorsel/";
        internal const string SahneYolu = "Assets/Scenes/";
        const string VekilYolu = "Assets/Sprites/NisaVekil/";
        const string AnimasyonYolu = "Assets/Animations/NisaGorsel/";

        // Tek seferlik teslim kurulumu. Mevcut prefab'lar üzerinde çalışmaz.
        public static void Kur()
        {
            if (File.Exists(PrefabYolu + "AnaMenu.prefab"))
                throw new InvalidOperationException("Görsel set zaten oluşturuldu.");

            SpriteHazirla();
            KarakterOlustur();
            EkranlariOlustur();
            ParkurSahnesi();
            ArayuzSahnesi();
            AssetDatabase.SaveAssets();
        }

        static void SpriteHazirla()
        {
            foreach (string dosya in Directory.GetFiles(VekilYolu, "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(dosya.Replace('\\', '/'));
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 32;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Point;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                bool karakterKaresi = char.IsDigit(Path.GetFileNameWithoutExtension(dosya)[^1]);
                var ayarlar = new TextureImporterSettings();
                importer.ReadTextureSettings(ayarlar);
                ayarlar.spriteMeshType = SpriteMeshType.FullRect;
                if (karakterKaresi)
                {
                    ayarlar.spriteAlignment = (int)SpriteAlignment.Custom;
                    ayarlar.spritePivot = new Vector2(.5f, .1f);
                }
                importer.SetTextureSettings(ayarlar);
                if (Path.GetFileName(dosya) == "Panel.png") importer.spriteBorder = Vector4.one * 8;
                importer.SaveAndReimport();
            }

            var atlas = new SpriteAtlas();
            atlas.SetPackingSettings(new SpriteAtlasPackingSettings { padding = 4 });
            atlas.SetTextureSettings(new SpriteAtlasTextureSettings
            {
                filterMode = FilterMode.Point, sRGB = true, generateMipMaps = false
            });
            atlas.SetPlatformSettings(new TextureImporterPlatformSettings
            {
                name = "DefaultTexturePlatform", maxTextureSize = 1024,
                textureCompression = TextureImporterCompression.Uncompressed
            });
            atlas.Add(new Object[] { AssetDatabase.LoadAssetAtPath<DefaultAsset>(VekilYolu.TrimEnd('/')) });
            AssetDatabase.CreateAsset(atlas, VekilYolu.TrimEnd('/') + ".spriteatlas");
        }

        static Sprite Resim(string ad) => AssetDatabase.LoadAssetAtPath<Sprite>(VekilYolu + ad + ".png");
        static GameObject Kaynak(string ad) => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Sarnic/" + ad + ".prefab");
        static GameObject GorselPrefab(string ad) => AssetDatabase.LoadAssetAtPath<GameObject>(PrefabYolu + ad + ".prefab");

        static GameObject Kopya(GameObject prefab, Transform parent, Vector3 konum, Quaternion rotasyon)
        {
            var kopya = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            kopya.transform.SetParent(parent, false);
            kopya.transform.SetPositionAndRotation(konum, rotasyon);
            return kopya;
        }

        static Transform Nokta(string ad, Transform parent, Vector3 konum)
        {
            var nokta = new GameObject(ad).transform;
            nokta.SetParent(parent, false);
            nokta.localPosition = konum;
            return nokta;
        }

        static void Kaydet(GameObject kok)
        {
            PrefabUtility.SaveAsPrefabAsset(kok, PrefabYolu + kok.name + ".prefab");
            Object.DestroyImmediate(kok);
        }

        static void Ata(Object hedef, string alan, Object deger)
        {
            var veri = new SerializedObject(hedef);
            veri.FindProperty(alan).objectReferenceValue = deger;
            veri.ApplyModifiedPropertiesWithoutUndo();
        }

        static void DiziAta(Object hedef, string alan, params Object[] degerler)
        {
            var veri = new SerializedObject(hedef);
            var dizi = veri.FindProperty(alan);
            dizi.arraySize = degerler.Length;
            for (int i = 0; i < degerler.Length; i++)
                dizi.GetArrayElementAtIndex(i).objectReferenceValue = degerler[i];
            veri.ApplyModifiedPropertiesWithoutUndo();
        }

        static void KarakterOlustur()
        {
            var kok = new GameObject("Fenerci");
            var animator = kok.AddComponent<Animator>();
            var kontrol = kok.AddComponent<SarnicKarakterGorseli>();
            var renderer = Nokta("Cizim", kok.transform, Vector3.zero).gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = Resim("Bekle0");
            renderer.sharedMaterial = Kaynak("TusSari").GetComponent<SpriteRenderer>().sharedMaterial;
            renderer.sortingOrder = 5;
            var fener = Nokta("ElIsigi", kok.transform, new Vector3(10 / 32f, 15 / 32f, 0));
            var isik = fener.gameObject.AddComponent<Light2D>();
            isik.lightType = Light2D.LightType.Point;
            isik.color = new Color(1, .72f, .36f);
            isik.intensity = .65f;
            isik.pointLightInnerRadius = .17f;
            isik.pointLightOuterRadius = 1.4f;
            isik.shadowsEnabled = false;
            Ata(kontrol, "ayak", Nokta("Ayak", kok.transform, Vector3.zero));
            Ata(kontrol, "elIsigi", fener);

            var controller = AnimatorController.CreateAnimatorControllerAtPath(AnimasyonYolu + "Fenerci.controller");
            var makine = controller.layers[0].stateMachine;
            foreach (var poz in Enum.GetValues(typeof(SarnicKarakterGorseli.Poz)))
            {
                string ad = poz.ToString();
                bool dongu = (int)(SarnicKarakterGorseli.Poz)poz <= (int)SarnicKarakterGorseli.Poz.Bati;
                float fps = ad == "Bekle" ? 4 : 9;
                var klip = new AnimationClip { name = ad, frameRate = fps };
                var kareler = new System.Collections.Generic.List<ObjectReferenceKeyframe>();
                var isikX = new AnimationCurve();
                var isikY = new AnimationCurve();
                Sprite resim;
                for (int i = 0; (resim = Resim(ad + i)); i++)
                {
                    float zaman = i / fps;
                    kareler.Add(new ObjectReferenceKeyframe { time = zaman, value = resim });
                    float x = ad == "Bati" ? -11f : 10f;
                    float y = 15 + (ad == "Zipla" ? new[] { 1, 5, 7 }[i] :
                        ad == "Inis" ? -new[] { 3, 2, 0 }[i] : ad == "Bekle" ? 0 : i % 2);
                    isikX.AddKey(zaman, x / 32);
                    isikY.AddKey(zaman, y / 32);
                }
                kareler.Add(new ObjectReferenceKeyframe
                {
                    time = kareler.Count / fps, value = dongu ? kareler[0].value : kareler[^1].value
                });
                AnimationUtility.SetObjectReferenceCurve(klip,
                    EditorCurveBinding.PPtrCurve("Cizim", typeof(SpriteRenderer), "m_Sprite"), kareler.ToArray());
                klip.SetCurve("ElIsigi", typeof(Transform), "localPosition.x", isikX);
                klip.SetCurve("ElIsigi", typeof(Transform), "localPosition.y", isikY);
                var yogunluk = ad == "Olum"
                    ? new AnimationCurve(new Keyframe(0, .65f), new Keyframe(4 / fps, 0))
                    : AnimationCurve.Constant(0, kareler[^1].time, .65f);
                klip.SetCurve("ElIsigi", typeof(Light2D), "m_Intensity", yogunluk);
                var ayar = AnimationUtility.GetAnimationClipSettings(klip);
                ayar.loopTime = dongu;
                AnimationUtility.SetAnimationClipSettings(klip, ayar);
                AssetDatabase.CreateAsset(klip, AnimasyonYolu + ad + ".anim");
                var durum = makine.AddState(ad);
                durum.motion = klip;
                if (ad == "Bekle") makine.defaultState = durum;
            }
            animator.runtimeAnimatorController = controller;
            Kaydet(kok);
        }
    }
}
