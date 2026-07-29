using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using MiniCiv;

public class BuildingSetupTool : EditorWindow
{
    [MenuItem("MiniCiv/1. Auto Setup New Buildings")]
    public static void SetupBuildings()
    {
        string fbxFolder = "Assets/Import/Building/fbx/full";
        string prefabFolder = "Assets/Resources/MiniCivData/Prefabs/Buildings";
        string dataFolder = "Assets/Resources/MiniCivData/Improvements";

        // Create directories if they don't exist
        if (!AssetDatabase.IsValidFolder("Assets/Resources/MiniCivData")) AssetDatabase.CreateFolder("Assets/Resources", "MiniCivData");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/MiniCivData/Prefabs")) AssetDatabase.CreateFolder("Assets/Resources/MiniCivData", "Prefabs");
        if (!AssetDatabase.IsValidFolder(prefabFolder)) AssetDatabase.CreateFolder("Assets/Resources/MiniCivData/Prefabs", "Buildings");

        string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { fbxFolder });
        int count = 0;

        foreach (string guid in fbxGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (!assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;

            string fileName = Path.GetFileNameWithoutExtension(assetPath);
            string prefabPath = $"{prefabFolder}/{fileName}.prefab";
            string dataPath = $"{dataFolder}/{fileName}_Data.asset";

            // 1. Create Prefab
            GameObject fbxModel = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (fbxModel == null) continue;

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(fbxModel);
            // User muốn tự chỉnh Scale nên ta giữ nguyên (1,1,1)
            
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            DestroyImmediate(instance);

            // 2. Create ScriptableObject Data
            CivImprovementData data = AssetDatabase.LoadAssetAtPath<CivImprovementData>(dataPath);
            bool isNew = false;
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<CivImprovementData>();
                isNew = true;
            }

            // Tên hiển thị viết hoa chữ cái đầu
            data.improvementName = char.ToUpper(fileName[0]) + fileName.Substring(1).Replace("_", " ");
            data.modelPrefab = prefab;

            // Thiết lập Logic địa hình
            data.validTerrains = new List<TerrainType>();
            if (fileName.ToLower().Contains("bridge"))
            {
                data.validTerrains.Add(TerrainType.Water);
                data.validTerrains.Add(TerrainType.Sand);
                data.turnsToBuild = 2;
                data.yieldBonus = new CivTileYield { Food = 0, Production = 1, Gold = 1 };
            }
            else
            {
                // Nhà cửa xây trên đất liền
                data.validTerrains.Add(TerrainType.Grassland);
                data.validTerrains.Add(TerrainType.Dirt);
                data.validTerrains.Add(TerrainType.Sand);
                data.validTerrains.Add(TerrainType.Forest);

                if (fileName.ToLower().Contains("smithy") || fileName.ToLower().Contains("prison"))
                {
                    data.turnsToBuild = 4;
                    data.yieldBonus = new CivTileYield { Food = 0, Production = 3, Gold = -1 };
                    data.workAnimationTrigger = "Hammering";
                }
                else if (fileName.ToLower().Contains("bakery") || fileName.ToLower().Contains("farm"))
                {
                    data.turnsToBuild = 2;
                    data.yieldBonus = new CivTileYield { Food = 3, Production = 0, Gold = 1 };
                    data.workAnimationTrigger = "Farming";
                }
                else if (fileName.ToLower().Contains("tavern") || fileName.ToLower().Contains("brewery"))
                {
                    data.turnsToBuild = 3;
                    data.yieldBonus = new CivTileYield { Food = 1, Production = 0, Gold = 3 };
                    data.workAnimationTrigger = "Hammering";
                }
                else 
                {
                    // Huts, Tents, Houses, v.v.
                    data.turnsToBuild = 2;
                    data.yieldBonus = new CivTileYield { Food = 1, Production = 1, Gold = 1 };
                    data.workAnimationTrigger = "Hammering";
                }
            }

            if (isNew)
            {
                AssetDatabase.CreateAsset(data, dataPath);
            }
            else
            {
                EditorUtility.SetDirty(data);
            }

            count++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"<color=green>[Thành công]</color> Đã tạo {count} Prefab và Dữ liệu công trình mới!");
    }
}
