using UnityEditor;
using UnityEngine;
using ArrowPuzzle.Model;
using System.Collections.Generic;

public class LevelDataGenerator : EditorWindow
{
    private int numberOfLevels = 20;
    private int baseGridSize = 5;
    private float baseDensity = 0.5f;
    private int baseLives = 5;

    [MenuItem("Tools/Generate Level Data")]
    public static void ShowWindow()
    {
        GetWindow<LevelDataGenerator>("Level Data Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Level Data Generator", EditorStyles.boldLabel);
        numberOfLevels = EditorGUILayout.IntField("Number of Levels", numberOfLevels);
        baseGridSize = EditorGUILayout.IntField("Base Grid Size", baseGridSize);
        baseDensity = EditorGUILayout.Slider("Base Arrow Density", baseDensity, 0f, 1f);
        baseLives = EditorGUILayout.IntField("Base Lives", baseLives);

        if (GUILayout.Button("Generate Levels"))
        {
            GenerateLevelData();
        }
    }

    void GenerateLevelData()
    {
        var levelDataAsset = ScriptableObject.CreateInstance<LevelDataAsset>();
        levelDataAsset.levels = new List<LevelData>();

        for (int i = 1; i <= numberOfLevels; i++)
        {
            int gridSize = baseGridSize + (i / 5);
            float density = Mathf.Min(baseDensity + (i * 0.02f), 0.9f);
            int lives = Mathf.Max(baseLives - (i / 10), 2);

            var levelData = new LevelData(i, gridSize, density, lives);
            levelDataAsset.levels.Add(levelData);
        }

        string path = EditorUtility.SaveFilePanelInProject("Save Level Data", "LevelDataAsset", "asset", "Save level data");
        if (!string.IsNullOrEmpty(path))
        {
            AssetDatabase.CreateAsset(levelDataAsset, path);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Success", $"Generated {numberOfLevels} levels!", "OK");
        }
    }
}
