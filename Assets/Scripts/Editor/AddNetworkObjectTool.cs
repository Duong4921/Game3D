using UnityEngine;
using UnityEditor;
using Fusion;

public class AddNetworkObjectTool
{
    [MenuItem("Tools/Auto-Fix Prefabs (Add NetworkObject)")]
    public static void AddNetworkObject()
    {
        int count = 0;
        
        // 1. Thêm vào tất cả nhân vật
        string[] characterGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs/Characters" });
        foreach (var guid in characterGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null && prefab.GetComponent<NetworkObject>() == null)
            {
                prefab.AddComponent<NetworkObject>();
                EditorUtility.SetDirty(prefab);
                Debug.Log($"<color=green>[Thành công]</color> Đã thêm NetworkObject vào: {prefab.name}");
                count++;
            }
        }
        
        // 2. Thêm vào thành phố (Civ City)
        string cityPath = "Assets/Prefabs/Props/Civ City.prefab";
        GameObject cityPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(cityPath);
        if (cityPrefab != null && cityPrefab.GetComponent<NetworkObject>() == null)
        {
            cityPrefab.AddComponent<NetworkObject>();
            EditorUtility.SetDirty(cityPrefab);
            Debug.Log($"<color=green>[Thành công]</color> Đã thêm NetworkObject vào: {cityPrefab.name}");
            count++;
        }

        if (count > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log($"<color=yellow>[Hoàn tất]</color> Đã sửa lỗi cho {count} Prefabs!");
        }
        else
        {
            Debug.Log("<color=cyan>[Bỏ qua]</color> Tất cả các Prefab đều đã có NetworkObject, không cần sửa gì thêm.");
        }
    }
}
