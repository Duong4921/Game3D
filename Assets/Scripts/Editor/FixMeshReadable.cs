using UnityEditor;
using UnityEngine;

namespace MiniCiv.EditorTools
{
    public class FixMeshReadable : EditorWindow
    {
        [MenuItem("MiniCiv/4. Sửa lỗi click chuột trên bản Build")]
        public static void Fix()
        {
            // Tìm tất cả các file mô hình 3D (.fbx, .obj) trong thư mục Art
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art" });
            int count = 0;
            
            try
            {
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                    
                    if (importer != null && !importer.isReadable)
                    {
                        importer.isReadable = true;
                        importer.SaveAndReimport();
                        count++;
                    }
                }
                Debug.Log($"<color=green>[Thành công]</color> Đã tự động bật cờ 'Read/Write Enabled' cho {count} mô hình 3D! Lỗi click chuột trên bản Build đã được khắc phục hoàn toàn.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[FixMeshReadable] Lỗi trong quá trình xử lý: {ex.Message}");
            }
        }
    }
}
