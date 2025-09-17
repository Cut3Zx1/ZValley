using UnityEngine;
using UnityEditor;
using System.IO;

public class WorkerRestoreTool : EditorWindow
{
    [MenuItem("Tools/🔧 Khôi Phục Worker Spawning")]
    public static void ShowWindow()
    {
        GetWindow<WorkerRestoreTool>("Worker Restore Tool");
    }

    void OnGUI()
    {
        GUILayout.Label("🔧 Tool Khôi Phục Worker Spawning", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.HelpBox("Tool này sẽ:\n1. Tạo lại prefabs WorkerUnit và DefenderUnit\n2. Đảm bảo chúng có đúng components\n3. Tự động gán vào CitizenManager", MessageType.Info);
        EditorGUILayout.Space();

        if (GUILayout.Button("🚀 TẠO LẠI VÀ KHÔI PHỤC TẤT CẢ", GUILayout.Height(50)))
        {
            RestoreWorkerSystem();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("🧑‍🌾 Chỉ tạo WorkerUnit Prefab", GUILayout.Height(30)))
        {
            CreateWorkerUnitPrefab();
        }

        if (GUILayout.Button("🛡️ Chỉ tạo DefenderUnit Prefab", GUILayout.Height(30)))
        {
            CreateDefenderUnitPrefab();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("🔄 Test Spawn Worker Ngay", GUILayout.Height(30)))
        {
            TestSpawnWorker();
        }
    }

    void RestoreWorkerSystem()
    {
        Debug.Log("🚀 Bắt đầu khôi phục Worker System...");

        // 1. Tạo prefabs
        CreateWorkerUnitPrefab();
        CreateDefenderUnitPrefab();

        // 2. Tìm và gán vào CitizenManager
        CitizenManager citizenManager = FindObjectOfType<CitizenManager>();
        if (citizenManager != null)
        {
            // Load prefabs từ Resources
            GameObject workerPrefabGO = Resources.Load<GameObject>("Prefabs/WorkerUnit");
            GameObject defenderPrefabGO = Resources.Load<GameObject>("Prefabs/DefenderUnit");

            if (workerPrefabGO != null)
            {
                WorkerUnit workerComponent = workerPrefabGO.GetComponent<WorkerUnit>();
                if (workerComponent != null)
                {
                    citizenManager.workerPrefab = workerComponent;
                    Debug.Log("✅ Đã gán WorkerUnit prefab vào CitizenManager");
                }
            }

            if (defenderPrefabGO != null)
            {
                DefenderUnit defenderComponent = defenderPrefabGO.GetComponent<DefenderUnit>();
                if (defenderComponent != null)
                {
                    citizenManager.defenderPrefab = defenderComponent;
                    Debug.Log("✅ Đã gán DefenderUnit prefab vào CitizenManager");
                }
            }

            // 3. Test spawn ngay
            EditorApplication.delayCall += () => {
                if (Application.isPlaying)
                {
                    citizenManager.ForceSpawnWorker();
                }
            };
        }

        Debug.Log("🎉 Khôi phục hoàn tất! Hãy chạy game để test.");
        EditorUtility.DisplayDialog("Hoàn thành!", "Worker System đã được khôi phục!\nPrefabs đã được tạo và gán.\nHãy chạy game để test.", "OK");
    }

    void CreateWorkerUnitPrefab()
    {
        Debug.Log("🧑‍🌾 Tạo WorkerUnit Prefab...");

        // Tạo GameObject
        GameObject worker = new GameObject("WorkerUnit");

        // Thêm components theo đúng thứ tự
        WorkerUnit workerUnit = worker.AddComponent<WorkerUnit>();
        Health health = worker.AddComponent<Health>();

        // Physics components
        Rigidbody2D rb = worker.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 0; // Top-down game

        CircleCollider2D collider = worker.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;

        // Visual component
        SpriteRenderer spriteRenderer = worker.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateWorkerSprite();
        spriteRenderer.sortingOrder = 10;

        // Configure components
        health.currentHealth = 100;
        health.maxHealth = 100;

        // Save prefab
        SavePrefab(worker, "WorkerUnit");
        Debug.Log("✅ WorkerUnit Prefab đã tạo thành công!");
    }

    void CreateDefenderUnitPrefab()
    {
        Debug.Log("🛡️ Tạo DefenderUnit Prefab...");

        GameObject defender = new GameObject("DefenderUnit");

        // Components
        DefenderUnit defenderUnit = defender.AddComponent<DefenderUnit>();
        Health health = defender.AddComponent<Health>();
        MeleeAttacker meleeAttacker = defender.AddComponent<MeleeAttacker>();

        // Physics
        Rigidbody2D rb = defender.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 0;

        CircleCollider2D collider = defender.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;

        // Visual
        SpriteRenderer spriteRenderer = defender.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateDefenderSprite();
        spriteRenderer.sortingOrder = 10;

        // Configure
        health.currentHealth = 120;
        health.maxHealth = 120;

        SavePrefab(defender, "DefenderUnit");
        Debug.Log("✅ DefenderUnit Prefab đã tạo thành công!");
    }

    void SavePrefab(GameObject obj, string name)
    {
        // Tạo thư mục
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Resources/Prefabs");

        string prefabPath = $"Assets/Prefabs/{name}.prefab";
        string resourcesPath = $"Assets/Resources/Prefabs/{name}.prefab";

        // Lưu prefab
        PrefabUtility.SaveAsPrefabAsset(obj, prefabPath);
        PrefabUtility.SaveAsPrefabAsset(obj, resourcesPath);

        DestroyImmediate(obj);
        AssetDatabase.Refresh();

        Debug.Log($"💾 Prefab {name} đã lưu tại: {prefabPath} và {resourcesPath}");
    }

    Sprite CreateWorkerSprite()
    {
        return CreateColorSprite(Color.blue, "WorkerSprite");
    }

    Sprite CreateDefenderSprite()
    {
        return CreateColorSprite(Color.red, "DefenderSprite");
    }

    Sprite CreateColorSprite(Color color, string name)
    {
        Directory.CreateDirectory("Assets/Sprites");

        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];

        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }

        texture.SetPixels(pixels);
        texture.Apply();

        // Save texture
        byte[] pngData = texture.EncodeToPNG();
        string texturePath = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(texturePath, pngData);

        // Import
        AssetDatabase.Refresh();
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(texturePath);
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
    }

    void TestSpawnWorker()
    {
        if (!Application.isPlaying)
        {
            EditorUtility.DisplayDialog("Lỗi", "Hãy chạy game trước khi test spawn!", "OK");
            return;
        }

        CitizenManager citizenManager = FindObjectOfType<CitizenManager>();
        if (citizenManager != null)
        {
            citizenManager.DebugCheckPrefabs();
            citizenManager.ForceSpawnWorker();
        }
        else
        {
            Debug.LogError("Không tìm thấy CitizenManager trong scene!");
        }
    }
}