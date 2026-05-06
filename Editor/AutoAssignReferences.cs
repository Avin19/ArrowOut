using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ArrowPuzzle.Bootstrap;
using ArrowPuzzle.Presenter;
using ArrowPuzzle.View;

public class AutoAssignReferences : EditorWindow
{
    [MenuItem("Tools/Auto-Assign References")]
    public static void ShowWindow()
    {
        GetWindow<AutoAssignReferences>("Auto-Assign References");
    }

    void OnGUI()
    {
        GUILayout.Label("Auto-Assign Scene References", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Assign HUDView to GameManager"))
        {
            AssignHUDView();
        }

        if (GUILayout.Button("Create & Assign LevelDataAsset"))
        {
            CreateAndAssignLevelData();
        }

        if (GUILayout.Button("Do Both"))
        {
            AssignHUDView();
            CreateAndAssignLevelData();
            EditorUtility.DisplayDialog("Done", "All references assigned!", "OK");
        }
    }

    void AssignHUDView()
    {
        var gameManager = FindObjectOfType<GameManager>();
        if (gameManager == null)
        {
            EditorUtility.DisplayDialog("Error", "GameManager not found in scene.", "OK");
            return;
        }

        var hudGO = GameObject.Find("HUD");
        if (hudGO == null)
        {
            EditorUtility.DisplayDialog("Error", "HUD GameObject not found in scene.", "OK");
            return;
        }

        // Add HUDView script if it doesn't exist
        var hudView = hudGO.GetComponent<HUDView>();
        if (hudView == null)
        {
            hudView = hudGO.AddComponent<HUDView>();
        }

        // Verify UIDocument exists
        var uiDocument = hudGO.GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            EditorUtility.DisplayDialog("Error", "UIDocument component not found on HUD GameObject.", "OK");
            return;
        }

        gameManager.hudView = hudView;
        EditorUtility.SetDirty(gameManager);
        EditorUtility.SetDirty(hudView);
        EditorUtility.DisplayDialog("Success", "HUDView script added and assigned to GameManager.", "OK");
    }

    void CreateAndAssignLevelData()
    {
        var levelManager = FindObjectOfType<LevelManager>();
        if (levelManager == null)
        {
            EditorUtility.DisplayDialog("Error", "LevelManager not found in scene.", "OK");
            return;
        }

        // Check if LevelDataAsset already exists
        var existingAsset = AssetDatabase.FindAssets("LevelDataAsset t:LevelDataAsset");
        if (existingAsset.Length > 0)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(existingAsset[0]);
            var levelDataAsset = AssetDatabase.LoadAssetAtPath<ArrowPuzzle.Model.LevelDataAsset>(assetPath);
            levelManager.levelDataAsset = levelDataAsset;
            EditorUtility.SetDirty(levelManager);
            EditorUtility.DisplayDialog("Success", "Existing LevelDataAsset assigned.", "OK");
            return;
        }

        // Create new LevelDataAsset
        var newAsset = ScriptableObject.CreateInstance<ArrowPuzzle.Model.LevelDataAsset>();
        
        // Generate 20 levels with increasing difficulty
        for (int i = 1; i <= 20; i++)
        {
            int gridSize = 5 + (i / 5);
            float density = Mathf.Min(0.5f + (i * 0.02f), 0.9f);
            int lives = Mathf.Max(5 - (i / 10), 2);

            var levelData = new ArrowPuzzle.Model.LevelData(i, gridSize, density, lives);
            newAsset.levels.Add(levelData);
        }

        string path = "Assets/Resources/LevelDataAsset.asset";
        AssetDatabase.CreateAsset(newAsset, path);
        AssetDatabase.SaveAssets();

        levelManager.levelDataAsset = newAsset;
        EditorUtility.SetDirty(levelManager);
        EditorUtility.DisplayDialog("Success", "LevelDataAsset created and assigned at " + path, "OK");
    }
}
