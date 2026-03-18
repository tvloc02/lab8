using UnityEngine;
using UnityEditor;

public class CreateEnemyPrefab
{
    [MenuItem("Tools/Create Enemy Prefab")]
    static void CreatePrefab()
    {
        // Create Enemy GameObject
        GameObject enemy = new GameObject("Enemy");

        // Add SpriteRenderer
        SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();

        // Add Collider
        enemy.AddComponent<BoxCollider2D>();

        // Ensure Prefabs folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        // Save as prefab
        string path = "Assets/Prefabs/Enemy.prefab";
        PrefabUtility.SaveAsPrefabAsset(enemy, path);

        // Destroy temporary object
        Object.DestroyImmediate(enemy);

        Debug.Log("Enemy Prefab Created at: " + path);
    }
}