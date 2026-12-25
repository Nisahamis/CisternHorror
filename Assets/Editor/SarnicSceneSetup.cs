#if UNITY_EDITOR
using Sarnic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Menü: Sarnic > Test Sahnesini Kur. Komut satırından: -executeMethod SarnicSceneSetup.CreateTestScene
/// Assets/Scenes/Game.unity sahnesini oluşturur: Main Camera + Game (GameManager, DebugHUD, MonsterPresencePlaceholder).
/// </summary>
public static class SarnicSceneSetup
{
    const string ScenePath = "Assets/Scenes/Game.unity";

    [MenuItem("Sarnic/Test Sahnesini Kur")]
    public static void CreateTestScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        camGo.AddComponent<AudioListener>();

        var game = new GameObject("Game");
        game.AddComponent<GameManager>();
        game.AddComponent<DebugHUD>();
        game.AddComponent<MonsterPresencePlaceholder>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        // Ekibin sahnelerini koru, bizimkini listede yoksa sona ekle.
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!scenes.Exists(s => s.path == ScenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[Sarnic] Test sahnesi hazır: " + ScenePath);
    }
}
#endif
