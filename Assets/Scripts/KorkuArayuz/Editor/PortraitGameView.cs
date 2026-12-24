using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace CisternHorror.KorkuArayuz.EditorTools
{
    /// <summary>
    /// Game View'a "Dikey 1080x1920" çözünürlüğünü ekler ve seçer.
    /// Bu ayar normalde her bilgisayarda ayrı tutulur; bu script sayesinde
    /// ekipteki herkes projeyi açtığında otomatik olarak eklenir.
    /// Elle tekrar uygulamak için: üst menü > CisternHorror > Game View: Dikey 1080x1920
    /// </summary>
    [InitializeOnLoad]
    static class PortraitGameView
    {
        const int Width = 1080;
        const int Height = 1920;
        const string Label = "Dikey 1080x1920";
        const string SessionKey = "CisternHorror.PortraitGameView.Done";
        const BindingFlags AnyInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags AnyMember = AnyInstance | BindingFlags.Static;

        static PortraitGameView()
        {
            if (SessionState.GetBool(SessionKey, false))
                return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += () => Apply(selectOnlyIfAdded: true);
        }

        [MenuItem("CisternHorror/Game View: Dikey 1080x1920")]
        static void ApplyFromMenu() => Apply(selectOnlyIfAdded: false);

        static void Apply(bool selectOnlyIfAdded)
        {
            try
            {
                var asm = typeof(Editor).Assembly;
                var sizesType = asm.GetType("UnityEditor.GameViewSizes", true);
                var groupEnum = asm.GetType("UnityEditor.GameViewSizeGroupType", true);
                var sizeType = asm.GetType("UnityEditor.GameViewSize", true);
                var sizeKind = asm.GetType("UnityEditor.GameViewSizeType", true);

                var instance = typeof(ScriptableSingleton<>).MakeGenericType(sizesType)
                    .GetProperty("instance", BindingFlags.Public | BindingFlags.Static)
                    .GetValue(null);
                var getGroup = sizesType.GetMethod("GetGroup", AnyInstance);
                var ctor = sizeType.GetConstructor(new[] { sizeKind, typeof(int), typeof(int), typeof(string) });

                bool added = false;
                foreach (var groupType in Enum.GetValues(groupEnum))
                {
                    object group;
                    try { group = getGroup.Invoke(instance, new[] { groupType }); }
                    catch { continue; }
                    if (group == null || FindIndex(group) >= 0)
                        continue;

                    // GameViewSizeType: 0 = AspectRatio, 1 = FixedResolution
                    var size = ctor.Invoke(new object[] { Enum.ToObject(sizeKind, 1), Width, Height, Label });
                    group.GetType().GetMethod("AddCustomSize", AnyInstance).Invoke(group, new[] { size });
                    added = true;
                }

                if (added)
                    sizesType.GetMethod("SaveToHDD", AnyInstance)?.Invoke(instance, null);

                if (selectOnlyIfAdded && !added)
                    return;

                var current = sizesType.GetProperty("currentGroup", AnyMember)?.GetValue(instance);
                int index = current == null ? -1 : FindIndex(current);
                if (index < 0)
                    return;

                var gameViewType = asm.GetType("UnityEditor.GameView", true);
                var select = gameViewType.GetMethod("SizeSelectionCallback", AnyInstance);
                var selectedIndex = gameViewType.GetProperty("selectedSizeIndex", AnyInstance);
                foreach (var view in Resources.FindObjectsOfTypeAll(gameViewType))
                {
                    if (select != null)
                        select.Invoke(view, new object[] { index, null });
                    else
                        selectedIndex?.SetValue(view, index);
                }

                if (added)
                    Debug.Log($"[CisternHorror] Game View çözünürlüğü eklendi ve seçildi: {Label}");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CisternHorror] Game View çözünürlüğü otomatik ayarlanamadı. " +
                                 "Game sekmesinden elle 1080x1920 ekleyin. (" + e.GetType().Name + ": " + e.Message + ")");
            }
        }

        static int FindIndex(object group)
        {
            var texts = (string[])group.GetType().GetMethod("GetDisplayTexts", AnyInstance).Invoke(group, null);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i].StartsWith(Label, StringComparison.Ordinal))
                    return i;
            }
            return -1;
        }
    }
}
