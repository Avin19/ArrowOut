using UnityEditor;
using UnityEngine;

public class FixArrowColliders : EditorWindow
{
    [MenuItem("Tools/Fix Arrow Colliders")]
    public static void ShowWindow()
    {
        GetWindow<FixArrowColliders>("Fix Arrow Colliders");
    }

    void OnGUI()
    {
        GUILayout.Label("Arrow Collider Setup", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Verify & Fix Arrow Prefab"))
        {
            FixArrowPrefab();
        }

        if (GUILayout.Button("Fix All Arrows in Scene"))
        {
            FixArrowsInScene();
        }
    }

    void FixArrowPrefab()
    {
        var arrowPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Arrow.prefab");
        if (arrowPrefab == null)
        {
            EditorUtility.DisplayDialog("Error", "Arrow prefab not found at Assets/Prefabs/Arrow.prefab", "OK");
            return;
        }

        // Ensure BoxCollider2D exists
        var collider = arrowPrefab.GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = arrowPrefab.AddComponent<BoxCollider2D>();
        }
        collider.size = new Vector2(0.8f, 0.8f);
        collider.isTrigger = false;

        // Ensure SpriteRenderer exists
        var spriteRenderer = arrowPrefab.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = arrowPrefab.AddComponent<SpriteRenderer>();
        }

        // Ensure Arrow script exists
        var arrow = arrowPrefab.GetComponent<ArrowPuzzle.Grid.Arrow>();
        if (arrow == null)
        {
            arrow = arrowPrefab.AddComponent<ArrowPuzzle.Grid.Arrow>();
        }

        EditorUtility.SetDirty(arrowPrefab);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Success", "Arrow prefab fixed with collider and components.", "OK");
    }

    void FixArrowsInScene()
    {
        var arrows = FindObjectsOfType<ArrowPuzzle.Grid.Arrow>();
        int fixed_count = 0;

        foreach (var arrow in arrows)
        {
            var collider = arrow.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = arrow.gameObject.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(0.8f, 0.8f);
                collider.isTrigger = false;
                fixed_count++;
            }
        }

        EditorUtility.DisplayDialog("Success", $"Fixed {fixed_count} arrows in scene with colliders.", "OK");
    }
}
