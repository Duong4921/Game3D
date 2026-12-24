using UnityEditor;
using UnityEngine;

namespace MiniCiv.EditorTools
{
    public class FixTerrainColliders : EditorWindow
    {
        [MenuItem("MiniCiv/5. Sửa lỗi kẹt lính (Tắt Convex)")]
        public static void Fix()
        {
            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Environment/Terrain" });
            int count = 0;
            
            try
            {
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab != null)
                    {
                        bool changed = false;
                        MeshCollider[] colliders = prefab.GetComponentsInChildren<MeshCollider>(true);
                        foreach (var col in colliders)
                        {
                            if (col.convex)
                            {
                                col.convex = false;
                                changed = true;
                            }
                        }
                        
                        if (changed)
                        {
                            EditorUtility.SetDirty(prefab);
                            count++;
                        }
                    }
                }
                AssetDatabase.SaveAssets();
                Debug.Log($"<color=green>[Thành công]</color> Đã tự động tắt Convex cho {count} Prefab địa hình! Bấm Play để test lại.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[FixTerrainColliders] Lỗi: {ex.Message}");
            }
        }
    }
}
