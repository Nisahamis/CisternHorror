using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Sarnic.Gorsel
{
    public static partial class NisaGorselKurulum
    {
        const string FontYolu = "Assets/SarnicGorsel/Fonts/";
        const string TmpAyarlari = "Assets/SarnicGorsel/Fonts/Resources/TMP Settings.asset";
        static readonly string Karakterler = string.Concat(Enumerable.Range('0', 10).Select(c => (char)c)) +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz ÇçĞğİıÖöŞşÜüÂâÎîÛû.,:;!?-—–+/'’‘\"“”…·&%×Ⅱ→↑\u00a0";

        public static void KullaniciTestiArayuzunuGuncelle()
        {
            TerminalFontuOlustur();
            foreach (var ekran in Ekranlar)
            {
                string yol = PrefabYolu + ekran + ".prefab";
                var kok = PrefabUtility.LoadPrefabContents(yol);
                try
                {
                    foreach (var eski in kok.GetComponentsInChildren<Text>(true)) TerminalYaziyaDonustur(eski);
                    if (ekran == "Acilis")
                    {
                        var alan = kok.transform.Find("GuvenliAlan");
                        var dugme = alan.Find("Basla");
                        if (dugme) Object.DestroyImmediate(dugme.gameObject);
                        var ipucu = alan.Find("Durum/AltBaslik").GetComponent<TMP_Text>();
                        KapakYazisiniYerlestir(ipucu);
                        Ata(kok.GetComponent<SarnicKapakHareketi>(), "dokunYazisi", ipucu);
                    }
                    PrefabUtility.SaveAsPrefabAsset(kok, yol);
                }
                finally { PrefabUtility.UnloadPrefabContents(kok); }
            }

            string cikisYolu = PrefabYolu + "OyunCikisi.prefab";
            var cikis = PrefabUtility.LoadPrefabContents(cikisYolu);
            try
            {
                var kadraj = cikis.GetComponent<SarnicCikisKadraj>();
                if (kadraj)
                {
                    Object.DestroyImmediate(kadraj);
                    for (int i = 0; i < cikis.transform.childCount; i++)
                        cikis.transform.GetChild(i).gameObject.SetActive(true);
                }
                PrefabUtility.SaveAsPrefabAsset(cikis, cikisYolu);
            }
            finally { PrefabUtility.UnloadPrefabContents(cikis); }
            AssetDatabase.SaveAssets();
            Debug.Log("[NISA] Terminal fontu, ekran prefab’ları ve çıkış güncellendi.");
        }

        static void TerminalFontuOlustur()
        {
            const string varlikYolu = FontYolu + "Resources/SarnicTerminal SDF.asset";
            if (!AssetDatabase.IsValidFolder(FontYolu + "Resources"))
                AssetDatabase.CreateFolder(FontYolu.TrimEnd('/'), "Resources");
            var ayarlar = AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpAyarlari);
            if (!ayarlar)
            {
                ayarlar = ScriptableObject.CreateInstance<TMP_Settings>();
                AssetDatabase.CreateAsset(ayarlar, TmpAyarlari);
            }
            var ayarVerisi = new SerializedObject(ayarlar);
            // Unity UI 2.6'ın TMP ayar biçimi. Eski kaynakları içe aktarma istemini önler.
            ayarVerisi.FindProperty("assetVersion").stringValue = "2";
            ayarVerisi.FindProperty("m_defaultFontSize").floatValue = 48;
            ayarVerisi.FindProperty("m_defaultAutoSizeMinRatio").floatValue = .65f;
            ayarVerisi.FindProperty("m_defaultAutoSizeMaxRatio").floatValue = 1;
            ayarVerisi.FindProperty("m_defaultTextMeshProTextContainerSize").vector2Value = new Vector2(20, 5);
            ayarVerisi.FindProperty("m_defaultTextMeshProUITextContainerSize").vector2Value = new Vector2(200, 50);
            ayarVerisi.FindProperty("m_GetFontFeaturesAtRuntime").boolValue = false;
            ayarVerisi.ApplyModifiedPropertiesWithoutUndo();
            Ata(ayarlar, "m_leadingCharacters", AssetDatabase.LoadAssetAtPath<TextAsset>(
                FontYolu + "TMP/LineBreaking Leading Characters.txt"));
            Ata(ayarlar, "m_followingCharacters", AssetDatabase.LoadAssetAtPath<TextAsset>(
                FontYolu + "TMP/LineBreaking Following Characters.txt"));
            AssetDatabase.SaveAssets();
            TMP_Settings.LoadDefaultSettings();

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(varlikYolu);
            if (!font)
            {
                var kaynak = AssetDatabase.LoadAssetAtPath<Font>(FontYolu + "SarnicTerminal.ttf");
                font = TMP_FontAsset.CreateFontAsset(kaynak, 68, 6, GlyphRenderMode.SDFAA, 1024, 1024,
                    AtlasPopulationMode.Dynamic, false);
                if (!font) throw new InvalidOperationException("Terminal fontu oluşturulamadı.");
                if (!font.TryAddCharacters(Karakterler, out string eksik))
                    throw new InvalidOperationException("Terminal fontunda eksik glifler: " + eksik);
                font.name = "SarnicTerminal SDF";
                font.atlasTexture.name = font.name + " Atlas";
                font.material.name = font.name + " Material";
                font.atlasPopulationMode = AtlasPopulationMode.Static;
                AssetDatabase.CreateAsset(font, varlikYolu);
                AssetDatabase.AddObjectToAsset(font.atlasTexture, font);
                AssetDatabase.AddObjectToAsset(font.material, font);
                EditorUtility.SetDirty(font);
            }

            Ata(ayarlar, "m_defaultFontAsset", font);
            AssetDatabase.SaveAssets();
        }

        static void TerminalYaziyaDonustur(Text eski)
        {
            var nesne = eski.gameObject;
            string metin = eski.text;
            var renk = eski.color;
            int boyut = eski.fontSize;
            bool kalin = eski.fontStyle is FontStyle.Bold or FontStyle.BoldAndItalic;
            int hizalama = (int)eski.alignment;
            var hizalamaTMP = (TextAlignmentOptions)((1 << (hizalama % 3)) | (1 << (8 + hizalama / 3)));
            Object.DestroyImmediate(eski);
            var yeni = nesne.AddComponent<TextMeshProUGUI>();
            SarnicTerminalYazi.Bicim(yeni, metin, boyut, hizalamaTMP, renk, kalin);
            if (nesne.transform.parent.TryGetComponent<Button>(out _))
                yeni.margin = new Vector4(44, 12, 44, 12);
        }

        static void KapakYazisiniYerlestir(TMP_Text ipucu)
        {
            var alan = (RectTransform)ipucu.transform.parent;
            alan.anchorMin = alan.anchorMax = new Vector2(.5f, 0);
            alan.anchoredPosition = new Vector2(0, 182);
            alan.sizeDelta = new Vector2(860, 118);
            ipucu.color = Fildisi;
            ipucu.fontStyle = FontStyles.Bold;
            SarnicTerminalYazi.Boyut(ipucu, 40, 66);
        }
    }
}
