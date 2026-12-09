using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class PlayModeStartSceneSetup
{
    // Replace this path with the exact path to your starting scene
    
    private const string StartScenePath = "Assets/Multiplayer_David/Scenes/LobbyScene.unity";
    // Main: "Assets/Multiplayer_David/Scenes/LobbyScene.unity"
    // Test: "Assets/Nathanael/Tutorial_Level.unity"

    static PlayModeStartSceneSetup()
    {
        SceneAsset startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartScenePath);
        if (startScene != null)
        {
            EditorSceneManager.playModeStartScene = startScene;
        }
        else
        {
            Debug.LogWarning($"PlayModeStartScene not found at path: {StartScenePath}");
        }
    }
}