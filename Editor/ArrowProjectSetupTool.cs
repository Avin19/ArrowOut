using UnityEditor;
using UnityEngine;
using System.IO;

public class ArrowProjectSetupTool : EditorWindow
{
    [MenuItem("Tools/Arrow Project Setup Tool")]
    public static void ShowWindow()
    {
        GetWindow<ArrowProjectSetupTool>("Arrow Project Setup");
    }

    void OnGUI()
    {
        GUILayout.Label("Arrow Puzzle Project Setup", EditorStyles.boldLabel);
        if (GUILayout.Button("Generate Required Files & Folders"))
        {
            GenerateFolders();
            GenerateCoreScripts();
            GenerateScene();
            EditorUtility.DisplayDialog("Done", "Project structure and core files created.", "OK");
        }
    }

    void GenerateFolders()
    {
        string[] folders = {
            "Assets/Scripts/Model",
            "Assets/Scripts/View",
            "Assets/Scripts/Presenter",
            "Assets/Scripts/Grid",
            "Assets/Scripts/PowerUps",
            "Assets/Scripts/Bootstrap",
            "Assets/Prefabs",
            "Assets/Scenes",
            "Assets/UI",
            "Assets/Editor",
            "Assets/Resources",
            "Assets/StreamingAssets"
        };
        foreach (var folder in folders)
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
        }
        AssetDatabase.Refresh();
    }

    void GenerateCoreScripts()
    {
        // Example: Only ArrowData for brevity. Add more as needed.
        string arrowDataPath = "Assets/Scripts/Model/ArrowData.cs";
        if (!File.Exists(arrowDataPath))
        {
            File.WriteAllText(arrowDataPath,
@"namespace ArrowPuzzle.Model
{
    public enum ArrowDirection { Up, Down, Left, Right }
    public enum ArrowState { Idle, Selected, Solved }
    public class ArrowData
    {
        public ArrowDirection Direction;
        public ArrowState State;
        public int X;
        public int Y;
        public ArrowData(ArrowDirection direction, int x, int y)
        {
            Direction = direction;
            State = ArrowState.Idle;
            X = x;
            Y = y;
        }
    }
}"
            );
        }
        AssetDatabase.Refresh();
    }

    void GenerateScene()
    {
        string scenePath = "Assets/Scenes/MainScene.unity";
        if (!File.Exists(scenePath))
        {
            var newScene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(newScene, scenePath);
        }
        AssetDatabase.Refresh();
    }
}
