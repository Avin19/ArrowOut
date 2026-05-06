using UnityEditor;
using UnityEngine;
using ArrowPuzzle.Model;
using System.Collections.Generic;

public class ArrowMapGenerator : EditorWindow
{
    private int gridSize = 5;
    private float arrowDensity = 0.5f;
    private List<ArrowData> previewArrows = new List<ArrowData>();

    [MenuItem("Tools/Arrow Map Generator")]
    public static void ShowWindow()
    {
        GetWindow<ArrowMapGenerator>("Arrow Map Generator");
    }

    void OnGUI()
    {
        gridSize = EditorGUILayout.IntField("Grid Size", gridSize);
        arrowDensity = EditorGUILayout.Slider("Arrow Density", arrowDensity, 0f, 1f);

        if (GUILayout.Button("Generate Map"))
        {
            GenerateArrowMap();
        }
        if (previewArrows.Count > 0)
        {
            GUILayout.Label("Preview:");
            for (int y = 0; y < gridSize; y++)
            {
                string row = "";
                for (int x = 0; x < gridSize; x++)
                {
                    var arrow = previewArrows.Find(a => a.X == x && a.Y == y);
                    row += arrow != null ? GetArrowSymbol(arrow.Direction) : ".";
                }
                GUILayout.Label(row);
            }
        }
        if (previewArrows.Count > 0 && GUILayout.Button("Save Map as Asset"))
        {
            SaveMapAsset();
        }
    }

    void GenerateArrowMap()
    {
        previewArrows.Clear();
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                if (Random.value < arrowDensity)
                {
                    var direction = (ArrowDirection)Random.Range(0, 4);
                    previewArrows.Add(new ArrowData(direction, x, y));
                }
            }
        }
    }

    void SaveMapAsset()
    {
        var map = new MapData(gridSize);
        map.Arrows.AddRange(previewArrows);
        string path = EditorUtility.SaveFilePanelInProject("Save Map", "ArrowMap", "asset", "Save generated arrow map");
        if (!string.IsNullOrEmpty(path))
        {
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<MapDataAsset>().Init(map), path);
            AssetDatabase.SaveAssets();
        }
    }

    string GetArrowSymbol(ArrowDirection dir)
    {
        switch (dir)
        {
            case ArrowDirection.Up: return "↑";
            case ArrowDirection.Down: return "↓";
            case ArrowDirection.Left: return "←";
            case ArrowDirection.Right: return "→";
            default: return ".";
        }
    }
}

public class MapDataAsset : ScriptableObject
{
    public MapData mapData;
    public MapDataAsset Init(MapData data) { mapData = data; return this; }
}
