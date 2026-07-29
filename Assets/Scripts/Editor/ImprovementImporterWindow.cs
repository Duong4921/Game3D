using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace MiniCiv.Editor
{
    public class ImprovementImporterWindow : EditorWindow
    {
        private string prefabFolderPath = "Assets/Prefab/Terrain";
        private string dataSavePath = "Assets/Resources/MiniCivData/Improvements";

        [MenuItem("MiniCiv/Improvement Data Generator")]
        public static void ShowWindow()
        {
            GetWindow<ImprovementImporterWindow>("Improvement Gen");
        }

        void OnGUI()
        {
            GUILayout.Label("Tự động đúc CivImprovementData từ Prefab", EditorStyles.boldLabel);
            
            prefabFolderPath = EditorGUILayout.TextField("Thư mục Prefab:", prefabFolderPath);
            dataSavePath = EditorGUILayout.TextField("Thư mục lưu Data:", dataSavePath);

            if (GUILayout.Button("QUÉT & TẠO DATA"))
            {
                RunGenerator();
            }
        }

        private void RunGenerator()
        {
            if (!Directory.Exists(dataSavePath)) Directory.CreateDirectory(dataSavePath);

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { prefabFolderPath });
            int createdCount = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path).ToLower();

                // Chỉ xử lý các prefab có khả năng là công trình
                // Bạn có thể tùy chỉnh các từ khóa hợp lệ ở đây
                if (!IsImprovementPrefab(fileName)) continue;

                string dataPath = $"{dataSavePath}/{fileName}_Data.asset";
                CivImprovementData data = AssetDatabase.LoadAssetAtPath<CivImprovementData>(dataPath);
                
                if (data == null)
                {
                    data = ScriptableObject.CreateInstance<CivImprovementData>();
                    AssetDatabase.CreateAsset(data, dataPath);
                    createdCount++;
                }

                // Cập nhật thông số
                data.improvementName = FormatName(fileName);
                data.modelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                
                // Cấu hình dựa trên tên
                AutoConfigureData(data, fileName);
                
                EditorUtility.SetDirty(data);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"<color=green>[ImprovementGen]</color> Hoàn tất! Đã cập nhật/tạo mới {createdCount} Improvement Data.");
        }

        private bool IsImprovementPrefab(string name)
        {
            // Lọc ra những prefab hợp lệ để làm công trình
            // Bao gồm: farm, mine, path, road, bridge, lumber, mill, dock, market...
            string[] validKeywords = { "farm", "mine", "path", "bridge", "lumber", "mill", "dock", "market", "castle", "tower", "building" };
            foreach (var kw in validKeywords)
            {
                if (name.Contains(kw)) return true;
            }
            return false;
        }

        private string FormatName(string rawName)
        {
            // Ví dụ: "building-farm" -> "Farm", "path-corner" -> "Path Corner"
            string cleanName = rawName.Replace("building-", "").Replace("unit-", "").Replace("-", " ");
            return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(cleanName);
        }

        private void AutoConfigureData(CivImprovementData data, string name)
        {
            data.validTerrains = new List<TerrainType>();

            if (name.Contains("farm"))
            {
                data.turnsToBuild = 3;
                data.workAnimationTrigger = "Farming";
                data.validTerrains.Add(TerrainType.Grassland);
                data.validTerrains.Add(TerrainType.Dirt);
                data.yieldBonus = new CivTileYield { Food = 2 };
            }
            else if (name.Contains("mine") || name.Contains("stone"))
            {
                data.turnsToBuild = 4;
                data.workAnimationTrigger = "Mining";
                data.validTerrains.Add(TerrainType.Mountain);
                data.yieldBonus = new CivTileYield { Production = 2 };
            }
            else if (name.Contains("lumber") || name.Contains("mill"))
            {
                data.turnsToBuild = 3;
                data.workAnimationTrigger = "Hammering";
                data.validTerrains.Add(TerrainType.Forest);
                data.yieldBonus = new CivTileYield { Production = 1, Gold = 1 };
            }
            else if (name.Contains("path") || name.Contains("road") || name.Contains("bridge"))
            {
                data.turnsToBuild = 1;
                data.workAnimationTrigger = "Hammering";
                data.validTerrains.Add(TerrainType.Grassland);
                data.validTerrains.Add(TerrainType.Sand);
                data.validTerrains.Add(TerrainType.Dirt);
                data.validTerrains.Add(TerrainType.Forest);
                if (name.Contains("bridge")) data.validTerrains.Add(TerrainType.Water);
                data.yieldBonus = new CivTileYield { Gold = 1 }; // Đường sá giúp giao thương
            }
            else
            {
                // Mặc định cho các công trình khác (Castle, Market...)
                data.turnsToBuild = 5;
                data.workAnimationTrigger = "Hammering";
                data.validTerrains.Add(TerrainType.Grassland);
                data.yieldBonus = new CivTileYield { Gold = 2 };
            }
        }
    }
}
