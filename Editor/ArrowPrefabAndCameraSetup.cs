using UnityEditor;
using UnityEngine;
using System.IO;

public class ArrowPrefabAndCameraSetup : EditorWindow
{
    [MenuItem("Tools/Setup Arrow Prefab & Camera")]
    public static void ShowWindow()
    {
        GetWindow<ArrowPrefabAndCameraSetup>("Setup Arrow & Camera");
    }

    void OnGUI()
    {
        GUILayout.Label("Arrow Prefab & Camera Setup", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Create Arrow Prefab"))
        {
            CreateArrowPrefab();
        }
        
        if (GUILayout.Button("Add Camera to Scene"))
        {
            AddCameraToScene();
        }
        
        if (GUILayout.Button("Setup Both"))
        {
            CreateArrowPrefab();
            AddCameraToScene();
            EditorUtility.DisplayDialog("Done", "Arrow prefab created and camera added to scene.", "OK");
        }
    }

    void CreateArrowPrefab()
    {
        string prefabPath = "Assets/Prefabs/Arrow.prefab";
        
        if (File.Exists(prefabPath))
        {
            EditorUtility.DisplayDialog("Info", "Arrow prefab already exists.", "OK");
            return;
        }

        // Create a new GameObject for the arrow
        GameObject arrowGO = new GameObject("Arrow");
        
        // Add SpriteRenderer
        SpriteRenderer spriteRenderer = arrowGO.AddComponent<SpriteRenderer>();
        spriteRenderer.color = Color.white;
        
        // Add BoxCollider2D
        BoxCollider2D collider = arrowGO.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(0.8f, 0.8f);
        
        // Add Arrow script
        arrowGO.AddComponent<ArrowPuzzle.Grid.Arrow>();
        
        // Create a simple arrow sprite (white square for now)
        Texture2D arrowTexture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        for (int x = 0; x < 64; x++)
        {
            for (int y = 0; y < 64; y++)
            {
                // Draw a simple arrow shape
                if ((y > 20 && y < 44 && x > 20 && x < 44) || // Center square
                    (y > 44 && x > 28 && x < 36)) // Bottom point
                {
                    arrowTexture.SetPixel(x, y, Color.white);
                }
                else
                {
                    arrowTexture.SetPixel(x, y, Color.clear);
                }
            }
        }
        arrowTexture.Apply();
        
        // Save texture
        string texturePath = "Assets/Resources/ArrowTexture.png";
        System.IO.File.WriteAllBytes(texturePath, arrowTexture.EncodeToPNG());
        AssetDatabase.ImportAsset(texturePath);
        
        // Load and assign sprite
        Sprite arrowSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        if (arrowSprite != null)
        {
            spriteRenderer.sprite = arrowSprite;
        }
        
        // Save as prefab
        PrefabUtility.SaveAsPrefabAsset(arrowGO, prefabPath);
        DestroyImmediate(arrowGO);
        
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Success", "Arrow prefab created at " + prefabPath, "OK");
    }

    void AddCameraToScene()
    {
        // Check if camera already exists
        Camera existingCamera = FindObjectOfType<Camera>();
        if (existingCamera != null)
        {
            EditorUtility.DisplayDialog("Info", "Camera already exists in scene.", "OK");
            return;
        }

        // Create camera GameObject
        GameObject cameraGO = new GameObject("Main Camera");
        Camera camera = cameraGO.AddComponent<Camera>();
        cameraGO.AddComponent<AudioListener>();
        cameraGO.tag = "MainCamera";
        
        // Position camera for 2D view
        cameraGO.transform.position = new Vector3(2f, 2f, -10f);
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        
        EditorUtility.DisplayDialog("Success", "Camera added to scene.", "OK");
    }
}
