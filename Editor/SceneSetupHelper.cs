using UnityEditor;
using UnityEngine;

public class SceneSetupHelper : EditorWindow
{
    [MenuItem("Tools/Setup Game Scene")]
    public static void ShowWindow()
    {
        GetWindow<SceneSetupHelper>("Setup Game Scene");
    }

    void OnGUI()
    {
        GUILayout.Label("Game Scene Setup", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Add GameManager to Scene"))
        {
            AddGameManager();
        }

        if (GUILayout.Button("Add LevelManager to Scene"))
        {
            AddLevelManager();
        }

        if (GUILayout.Button("Setup Both"))
        {
            AddGameManager();
            AddLevelManager();
            EditorUtility.DisplayDialog("Done", "GameManager and LevelManager added to scene.", "OK");
        }
    }

    void AddGameManager()
    {
        var existing = FindObjectOfType<ArrowPuzzle.Bootstrap.GameManager>();
        if (existing != null)
        {
            EditorUtility.DisplayDialog("Info", "GameManager already exists in scene.", "OK");
            return;
        }

        GameObject gmObj = new GameObject("GameManager");
        gmObj.AddComponent<ArrowPuzzle.Bootstrap.GameManager>();
        EditorUtility.DisplayDialog("Success", "GameManager added to scene.", "OK");
    }

    void AddLevelManager()
    {
        var existing = FindObjectOfType<ArrowPuzzle.Presenter.LevelManager>();
        if (existing != null)
        {
            EditorUtility.DisplayDialog("Info", "LevelManager already exists in scene.", "OK");
            return;
        }

        GameObject lmObj = new GameObject("LevelManager");
        lmObj.AddComponent<ArrowPuzzle.Presenter.LevelManager>();
        EditorUtility.DisplayDialog("Success", "LevelManager added to scene.", "OK");
    }
}
