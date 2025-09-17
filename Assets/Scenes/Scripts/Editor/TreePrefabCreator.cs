using UnityEngine;
using UnityEditor;
using System.IO;

public class TreePrefabCreator : EditorWindow
{
    [MenuItem("Tools/Tạo TreeNode Prefab Mới")]
    public static void ShowWindow()
    {
        CreateTreeNodePrefab();
    }

    static void CreateTreeNodePrefab()
    {
        Debug.Log("🌳 Đang tạo TreeNode Prefab mới...");
        
        // Tạo GameObject mới
        GameObject tree = new GameObject("TreeNode");
        
        // Thêm TreeNode component (quan trọng!)
        TreeNode treeNode = tree.AddComponent<TreeNode>();
        
        // Thêm collider
        BoxCollider2D collider = tree.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;
        
        // Thêm sprite renderer
        SpriteRenderer spriteRenderer = tree.AddComponent<SpriteRenderer>();
        
        // Tạo sprite màu nâu
        Sprite treeSprite = CreateTreeSprite();
        spriteRenderer.sprite = treeSprite;
        spriteRenderer.sortingOrder = 5;
        
        // Cấu hình TreeNode
        if (treeNode != null)
        {
            treeNode.gatherPerSec = 1f;
            treeNode.amount = 25;
        }
        
        // Lưu prefab
        string prefabPath = "Assets/Prefabs/TreeNode.prefab";
        string resourcesPath = "Assets/Resources/Prefabs/TreeNode.prefab";
        
        // Tạo thư mục nếu chưa có
        Directory.CreateDirectory("Assets/Prefabs");
        Directory.CreateDirectory("Assets/Resources/Prefabs");
        
        // Lưu prefab ở cả 2 vị trí
        PrefabUtility.SaveAsPrefabAsset(tree, prefabPath);
        PrefabUtility.SaveAsPrefabAsset(tree, resourcesPath);
        
        // Xóa trong scene
        DestroyImmediate(tree);
        
        Debug.Log("✅ TreeNode Prefab đã tạo thành công!");
        Debug.Log($"📍 Lưu tại: {prefabPath} và {resourcesPath}");
        
        EditorUtility.DisplayDialog("Hoàn thành!", "TreeNode Prefab đã được tạo thành công!\nBây giờ bạn có thể gán vào ResourceSpawner.", "OK");
    }
    
    static Sprite CreateTreeSprite()
    {
        // Tạo texture màu nâu
        Texture2D texture = new Texture2D(64, 64);
        Color treeColor = new Color(0.6f, 0.3f, 0.1f); // Màu nâu cây
        
        Color[] pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = treeColor;
        }
        
        texture.SetPixels(pixels);
        texture.Apply();
        
        // Lưu texture
        byte[] pngData = texture.EncodeToPNG();
        string texturePath = "Assets/Sprites/TreeSprite.png";
        
        Directory.CreateDirectory("Assets/Sprites");
        File.WriteAllBytes(texturePath, pngData);
        
        // Import texture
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
        
        // Return sprite
        return AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
    }
}