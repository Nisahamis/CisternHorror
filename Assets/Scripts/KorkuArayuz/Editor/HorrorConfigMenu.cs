using UnityEditor;
using UnityEngine;

namespace CisternHorror.KorkuArayuz.EditorTools
{
    static class HorrorConfigMenu
    {
        const string Folder = "Assets/Resources";
        const string AssetPath = Folder + "/" + HorrorConfig.ResourceName + ".asset";

        [MenuItem("CisternHorror/Korku ayar dosyası oluştur")]
        static void CreateOrSelect()
        {
            var config = AssetDatabase.LoadAssetAtPath<HorrorConfig>(AssetPath);
            if (config == null)
            {
                if (!AssetDatabase.IsValidFolder(Folder))
                    AssetDatabase.CreateFolder("Assets", "Resources");
                config = ScriptableObject.CreateInstance<HorrorConfig>();
                AssetDatabase.CreateAsset(config, AssetPath);
                AssetDatabase.SaveAssets();
            }
            Selection.activeObject = config;
            EditorGUIUtility.PingObject(config);
        }
    }
}
