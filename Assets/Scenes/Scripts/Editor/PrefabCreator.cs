using UnityEngine;
using UnityEditor;
using System.IO;

public class PrefabCreator : EditorWindow
{
    private string prefabPath = "Assets/Prefabs/";
    private string resourcesPrefabPath = "Assets/Resources/Prefabs/";
    private string spritePath = "Assets/Sprites/";

    [MenuItem("Tools/Tạo Prefabs Game Z-Valley")]
    public static void ShowWindow()
    {
        GetWindow<PrefabCreator>("Prefab Creator");
    }

    void OnGUI()
    {
        GUILayout.Label("🎮 Tạo Prefabs Tự Động cho Game Z-Valley", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        prefabPath = EditorGUILayout.TextField("Thư mục Prefabs:", prefabPath);
        spritePath = EditorGUILayout.TextField("Thư mục Sprites:", spritePath);
        EditorGUILayout.Space();

        EditorGUILayout.HelpBox("Tool này sẽ tự động tạo tất cả prefabs cần thiết cho game.", MessageType.Info);
        EditorGUILayout.Space();

        if (GUILayout.Button("🧑‍🌾 Tạo WorkerUnit Prefab", GUILayout.Height(30)))
        {
            CreateWorkerUnitPrefab();
        }

        if (GUILayout.Button("🛡️ Tạo DefenderUnit Prefab", GUILayout.Height(30)))
        {
            CreateDefenderUnitPrefab();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("🌳 Tạo TreeNode Prefab", GUILayout.Height(30)))
        {
            CreateTreeNodePrefab();
        }

        if (GUILayout.Button("🪨 Tạo RockNode Prefab", GUILayout.Height(30)))
        {
            CreateRockNodePrefab();
        }

        if (GUILayout.Button("🫐 Tạo Berry Prefab", GUILayout.Height(30)))
        {
            CreateBerryPrefab();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("👹 Tạo Enemy Prefabs", GUILayout.Height(30)))
        {
            CreateEnemyPrefabs();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("🧱 Tạo Wall Prefabs", GUILayout.Height(30)))
        {
            CreateWallPrefabs();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("✨ TẠO TẤT CẢ PREFABS", GUILayout.Height(50)))
        {
            CreateAllPrefabs();
        }
    }

    void CreateWorkerUnitPrefab()
    {
        Debug.Log("🧑‍🌾 Đang tạo WorkerUnit Prefab...");
        
        // Tạo GameObject
        GameObject worker = new GameObject("WorkerUnit");
        
        // Thêm components
        worker.AddComponent<WorkerUnit>();
        worker.AddComponent<Health>();
        
        var rb = worker.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 0; // Top-down game
        
        var collider = worker.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        
        var sprite = worker.AddComponent<SpriteRenderer>();
        sprite.sprite = CreateAndSaveColorSprite(Color.blue, "WorkerSprite");
        sprite.sortingOrder = 10;

        // Tạo prefab
        SavePrefab(worker, "WorkerUnit");
        
        Debug.Log("✅ WorkerUnit Prefab đã tạo thành công!");
    }

    void CreateDefenderUnitPrefab()
    {
        Debug.Log("🛡️ Đang tạo DefenderUnit Prefab...");
        
        GameObject defender = new GameObject("DefenderUnit");
        
        defender.AddComponent<DefenderUnit>();
        defender.AddComponent<Health>();
        defender.AddComponent<MeleeAttacker>();
        
        var rb = defender.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 0;
        
        var collider = defender.AddComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        
        var sprite = defender.AddComponent<SpriteRenderer>();
        sprite.sprite = CreateAndSaveColorSprite(Color.red, "DefenderSprite");
        sprite.sortingOrder = 10;

        SavePrefab(defender, "DefenderUnit");
        Debug.Log("✅ DefenderUnit Prefab đã tạo thành công!");
    }

    void CreateTreeNodePrefab()
    {
        Debug.Log("🌳 Đang tạo TreeNode Prefab...");
        
        GameObject tree = new GameObject("TreeNode");
        
        tree.AddComponent<TreeNode>();
        
        var collider = tree.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        
        var sprite = tree.AddComponent<SpriteRenderer>();
        sprite.sprite = CreateAndSaveColorSprite(new Color(0.6f, 0.3f, 0.1f), "TreeSprite"); // Màu nâu
        sprite.sortingOrder = 5;

        SavePrefab(tree, "TreeNode");
        Debug.Log("✅ TreeNode Prefab đã tạo thành công!");
    }

    void CreateRockNodePrefab()
    {
        Debug.Log("🪨 Đang tạo RockNode Prefab...");
        
        GameObject rock = new GameObject("RockNode");
        
        rock.AddComponent<RockNode>();
        
        var collider = rock.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one * 1.2f;
        
        var sprite = rock.AddComponent<SpriteRenderer>();
        sprite.sprite = CreateAndSaveColorSprite(Color.gray, "RockSprite");
        sprite.sortingOrder = 5;

        SavePrefab(rock, "RockNode");
        Debug.Log("✅ RockNode Prefab đã tạo thành công!");
    }

    void CreateBerryPrefab()
    {
        Debug.Log("🫐 Đang tạo Berry Prefab...");
        
        GameObject berry = new GameObject("Berry");
        
        berry.AddComponent<ResourceNode>();
        
        var collider = berry.AddComponent<CircleCollider2D>();
        collider.radius = 0.4f;
        
        var sprite = berry.AddComponent<SpriteRenderer>();
        sprite.sprite = CreateAndSaveCircleSprite(Color.red, "BerrySprite");
        sprite.sortingOrder = 5;

        SavePrefab(berry, "Berry");
        Debug.Log("✅ Berry Prefab đã tạo thành công!");
    }

    void CreateEnemyPrefabs()
    {
        Debug.Log("👹 Đang tạo Enemy Prefabs...");
        
        // BaseEnemy
        GameObject baseEnemy = new GameObject("BaseEnemy");
        baseEnemy.AddComponent<BaseEnemy>();
        baseEnemy.AddComponent<Health>();
        
        var rb1 = baseEnemy.AddComponent<Rigidbody2D>();
        rb1.freezeRotation = true;
        rb1.gravityScale = 0;
        
        baseEnemy.AddComponent<CapsuleCollider2D>();
        
        var sprite1 = baseEnemy.AddComponent<SpriteRenderer>();
        sprite1.sprite = CreateAndSaveColorSprite(Color.black, "BaseEnemySprite");
        sprite1.sortingOrder = 10;

        SavePrefab(baseEnemy, "BaseEnemy");

        // GoblinEnemy  
        GameObject goblin = new GameObject("GoblinEnemy");
        goblin.AddComponent<GoblinEnemy>();
        goblin.AddComponent<Health>();
        
        var rb2 = goblin.AddComponent<Rigidbody2D>();
        rb2.freezeRotation = true;
        rb2.gravityScale = 0;
        
        goblin.AddComponent<CapsuleCollider2D>();
        
        var sprite2 = goblin.AddComponent<SpriteRenderer>();
        sprite2.sprite = CreateAndSaveColorSprite(Color.green, "GoblinSprite");
        sprite2.sortingOrder = 10;

        SavePrefab(goblin, "GoblinEnemy");
        
        Debug.Log("✅ Enemy Prefabs đã tạo thành công!");
    }

    void CreateWallPrefabs()
    {
        Debug.Log("🧱 Đang tạo Wall Prefabs...");
        
        // WallSegment
        GameObject wall = new GameObject("WallSegment");
        //wall.AddComponent<WallSegment>();
        wall.AddComponent<Health>();
        
        var wallCollider = wall.AddComponent<BoxCollider2D>();
        wallCollider.size = new Vector2(1, 1.5f);
        
        var wallSprite = wall.AddComponent<SpriteRenderer>();
        wallSprite.sprite = CreateAndSaveColorSprite(new Color(0.5f, 0.3f, 0.1f), "WallSprite"); // Màu nâu đậm
        wallSprite.sortingOrder = 8;

        SavePrefab(wall, "WallSegment");
            
        // DefensePost
        GameObject post = new GameObject("DefensePost");
        //post.AddComponent<DefensePost>();
        
        var postCollider = post.AddComponent<CircleCollider2D>();
        postCollider.radius = 0.3f;
        
        var postSprite = post.AddComponent<SpriteRenderer>();
        postSprite.sprite = CreateAndSaveCircleSprite(Color.green, "DefensePostSprite");
        postSprite.sortingOrder = 7;

        SavePrefab(post, "DefensePost");
        
        Debug.Log("✅ Wall Prefabs đã tạo thành công!");
    }

    void CreateAllPrefabs()
    {
        Debug.Log("🚀 Bắt đầu tạo TẤT CẢ Prefabs...");
        
        CreateWorkerUnitPrefab();
        CreateDefenderUnitPrefab();
        CreateTreeNodePrefab();
        CreateRockNodePrefab();
        CreateBerryPrefab();
        CreateEnemyPrefabs();
        CreateWallPrefabs();
        
        Debug.Log("🎉 ĐÃ TẠO THÀNH CÔNG TẤT CẢ PREFABS!");
        EditorUtility.DisplayDialog("Hoàn thành!", "Đã tạo thành công tất cả Prefabs!\nKiểm tra thư mục: " + prefabPath, "OK");
    }

    void SavePrefab(GameObject obj, string name)
    {
        // Tạo thư mục nếu chưa có
        if (!Directory.Exists(prefabPath))
        {
            Directory.CreateDirectory(prefabPath);
        }
        
        if (!Directory.Exists(resourcesPrefabPath))
        {
            Directory.CreateDirectory(resourcesPrefabPath);
        }

        // Tạo prefab ở thư mục chính
        string path = prefabPath + name + ".prefab";
        GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(obj, path);
        
        // Cũng lưu vào Resources để có thể load tự động
        string resourcesPath = resourcesPrefabPath + name + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(obj, resourcesPath);
        
        Debug.Log($"✅ Prefab {name} đã lưu tại: {path} và {resourcesPath}");
        
        // Xóa GameObject trong scene
        DestroyImmediate(obj);
    }

    Sprite CreateAndSaveColorSprite(Color color, string name)
    {
        // Tạo thư mục sprites nếu chưa có
        if (!Directory.Exists(spritePath))
        {
            Directory.CreateDirectory(spritePath);
        }

        // Tạo texture 64x64
        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Lưu texture thành file PNG
        byte[] pngData = texture.EncodeToPNG();
        string texturePath = spritePath + name + ".png";
        File.WriteAllBytes(texturePath, pngData);
        
        // Import và cấu hình texture
        AssetDatabase.Refresh();
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point; // Pixel perfect
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(texturePath);
        }
        
        // Load và return sprite
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        return sprite;
    }

    Sprite CreateAndSaveCircleSprite(Color color, string name)
    {
        // Tạo thư mục sprites nếu chưa có
        if (!Directory.Exists(spritePath))
        {
            Directory.CreateDirectory(spritePath);
        }

        Texture2D texture = new Texture2D(64, 64);
        Color[] pixels = new Color[64 * 64];
        
        Vector2 center = Vector2.one * 32;
        float radius = 30;
        
        for (int x = 0; x < 64; x++)
        {
            for (int y = 0; y < 64; y++)
            {
                Vector2 pos = new Vector2(x, y);
                float dist = Vector2.Distance(pos, center);
                
                if (dist <= radius)
                    pixels[x + y * 64] = color;
                else
                    pixels[x + y * 64] = Color.clear;
            }
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Lưu texture thành file PNG
        byte[] pngData = texture.EncodeToPNG();
        string texturePath = spritePath + name + ".png";
        File.WriteAllBytes(texturePath, pngData);
        
        // Import và cấu hình texture
        AssetDatabase.Refresh();
        TextureImporter importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point; // Pixel perfect
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            AssetDatabase.ImportAsset(texturePath);
        }
        
        // Load và return sprite
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
        return sprite;
    }
}