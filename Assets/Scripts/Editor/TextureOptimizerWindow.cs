using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class TextureOptimizerWindow : EditorWindow
{
    private List<Texture2D> allTextures = new List<Texture2D>();
    private Vector2 scrollPosition;

    [MenuItem("Tools/Lab 7 Texture Optimizer")]
    public static void ShowWindow()
    {
        GetWindow<TextureOptimizerWindow>("Texture Optimizer");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("CÔNG CỤ QUẢN LÝ TEXTURE (LAB 7)", EditorStyles.boldLabel);
        GUILayout.Label("Giúp tìm kiếm và bôi đen hàng loạt ảnh để tối ưu hóa.", EditorStyles.wordWrappedLabel);
        GUILayout.Space(10);

        GUI.backgroundColor = Color.cyan;
        if (GUILayout.Button("1. Quét toàn bộ Texture trong thư mục Assets", GUILayout.Height(40)))
        {
            ScanTextures();
        }
        GUI.backgroundColor = Color.white;

        if (allTextures.Count > 0)
        {
            GUILayout.Space(10);
            EditorGUILayout.HelpBox($"Đã tìm thấy {allTextures.Count} ảnh (Texture) trong thư mục Assets.", MessageType.Info);

            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("2. TỰ ĐỘNG TỐI ƯU TẤT CẢ (Auto Optimize)", GUILayout.Height(40)))
            {
                if (EditorUtility.DisplayDialog("Xác nhận", "Tính năng này sẽ tự động chạy ngầm, bật Mipmap và nén Crunch cho toàn bộ ảnh mà không làm hỏng định dạng (Sprite/NormalMap). Bạn có chắc không?", "Tiến hành", "Hủy"))
                {
                    AutoOptimizeAll();
                }
            }
            GUI.backgroundColor = Color.white;

            GUILayout.Space(10);
            
            // Danh sách hiển thị chi tiết từng ảnh
            scrollPosition = GUILayout.BeginScrollView(scrollPosition);

            foreach (var tex in allTextures)
            {
                if (tex == null) continue;

                GUILayout.BeginHorizontal(EditorStyles.helpBox);
                
                // Hiển thị Thumbnail (Ảnh thu nhỏ)
                GUILayout.Box(tex, GUILayout.Width(50), GUILayout.Height(50));
                
                // Hiển thị thông tin
                GUILayout.BeginVertical();
                GUILayout.Label(tex.name, EditorStyles.boldLabel);
                GUILayout.Label($"Kích thước: {tex.width} x {tex.height}");
                
                // Kiểm tra xem đã bật Mipmap chưa
                string path = AssetDatabase.GetAssetPath(tex);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    if (importer.mipmapEnabled)
                        GUILayout.Label("<color=green>Mipmap: ĐÃ BẬT</color>", new GUIStyle(GUI.skin.label) { richText = true });
                    else
                        GUILayout.Label("<color=red>Mipmap: CHƯA BẬT</color>", new GUIStyle(GUI.skin.label) { richText = true });
                }
                GUILayout.EndVertical();

                // Nút chọn ảnh đơn lẻ
                if (GUILayout.Button("Tìm & Chọn", GUILayout.Width(100), GUILayout.Height(50)))
                {
                    Selection.activeObject = tex;
                    EditorGUIUtility.PingObject(tex);
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
        }
    }

    private void ScanTextures()
    {
        allTextures.Clear();
        
        // Tìm tất cả file Texture2D trong thư mục Assets
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" });
        
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            
            if (tex != null)
            {
                allTextures.Add(tex);
            }
        }
    }

    private void AutoOptimizeAll()
    {
        int count = 0;
        foreach (var tex in allTextures)
        {
            if (tex == null) continue;
            string path = AssetDatabase.GetAssetPath(tex);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                
                // Bật Mipmap (Bỏ qua nếu là UI Sprite vì UI không cần Mipmap)
                if (!importer.mipmapEnabled && importer.textureType != TextureImporterType.Sprite)
                {
                    importer.mipmapEnabled = true;
                    changed = true;
                }

                // Bật Crunch Compression
                if (!importer.crunchedCompression)
                {
                    importer.crunchedCompression = true;
                    importer.compressionQuality = 50;
                    changed = true;
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                    count++;
                }
            }
        }
        EditorUtility.DisplayDialog("Hoàn thành", $"Đã tự động bật Mipmap và nén Crunch thành công cho {count} file ảnh!", "Quá Tuyệt");
    }
}
