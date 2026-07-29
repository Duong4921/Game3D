using UnityEngine;
using UnityEditor;
using System.IO;

namespace MiniCiv.Editor
{
    public class KenneyTerrainImporter : EditorWindow
    {
        private string fbxFolderPath = "Assets/Import/Civ/kenney_hexagon-kit/Models/FBX format";
        private string prefabSavePath = "Assets/Prefabs/Terrain";
        private string dataSavePath = "Assets/Resources/MiniCivData/Terrain";

        [MenuItem("MiniCiv/Kenney Batch Importer")]
        public static void ShowWindow()
        {
            GetWindow<KenneyTerrainImporter>("Kenney Importer");
        }

        void OnGUI()
        {
            GUILayout.Label("Tự động Import Địa hình (Terrain)", EditorStyles.boldLabel);
            
            fbxFolderPath = EditorGUILayout.TextField("Thư mục chứa FBX:", fbxFolderPath);
            prefabSavePath = EditorGUILayout.TextField("Thư mục lưu Prefab:", prefabSavePath);
            dataSavePath = EditorGUILayout.TextField("Thư mục lưu Dữ liệu (Data):", dataSavePath);

            if (GUILayout.Button("BẮT ĐẦU IMPORT"))
            {
                RunImport();
            }
        }

        private void RunImport()
        {
            if (!Directory.Exists(prefabSavePath)) Directory.CreateDirectory(prefabSavePath);
            if (!Directory.Exists(dataSavePath)) Directory.CreateDirectory(dataSavePath);

            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { fbxFolderPath });
            int importedCount = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path).ToLower();

                // Bỏ qua Building và Unit, để dành cho Tool sau
                if (fileName.StartsWith("building") || fileName.StartsWith("unit"))
                {
                    continue;
                }

                // --- 1. Sinh Dữ liệu (CivTerrainData) ---
                string dataPath = $"{dataSavePath}/{fileName}.asset";
                CivTerrainData terrainData = AssetDatabase.LoadAssetAtPath<CivTerrainData>(dataPath);
                
                if (terrainData == null)
                {
                    terrainData = ScriptableObject.CreateInstance<CivTerrainData>();
                    ConfigureTerrainData(terrainData, fileName);
                    AssetDatabase.CreateAsset(terrainData, dataPath);
                }

                // --- 2. Sinh Prefab ---
                string prefabPath = $"{prefabSavePath}/{fileName}.prefab";
                if (!File.Exists(prefabPath))
                {
                    GameObject fbxModel = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (fbxModel != null)
                    {
                        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(fbxModel);
                        
                        // Thêm MeshCollider để click chuột trúng
                        var mc = instance.AddComponent<MeshCollider>();
                        mc.convex = true;

                        PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
                        DestroyImmediate(instance);
                        importedCount++;
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"<color=green>[Importer]</color> Hoàn tất! Đã tự động sinh {importedCount} Prefabs và Dữ liệu mới.");
        }

        private void ConfigureTerrainData(CivTerrainData data, string fileName)
        {
            data.isWalkable = true;
            data.movementCost = 1;

            if (fileName.Contains("water") || fileName.Contains("bridge"))
            {
                data.terrainType = TerrainType.Water;
                data.isWalkable = false;
                if (fileName.Contains("island")) data.isWalkable = true; // Cồn cát trên nước đi được
            }
            else if (fileName.Contains("sand"))
            {
                data.terrainType = TerrainType.Sand;
                data.movementCost = 2; // Đi trên cát hơi mệt
            }
            else if (fileName.Contains("stone") || fileName.Contains("mountain"))
            {
                data.terrainType = TerrainType.Mountain;
                data.isWalkable = false; // Núi không cho đi
            }
            else if (fileName.Contains("dirt"))
            {
                data.terrainType = TerrainType.Dirt;
            }
            else if (fileName.Contains("river"))
            {
                data.terrainType = TerrainType.River;
                data.isWalkable = false; // Sông tạm thời không cho qua
            }
            else if (fileName.Contains("path"))
            {
                data.terrainType = TerrainType.Path;
                data.movementCost = 1; 
            }
            else if (fileName.Contains("forest"))
            {
                data.terrainType = TerrainType.Forest;
                data.movementCost = 2; // Xuyên rừng mất sức
            }
            else
            {
                data.terrainType = TerrainType.Grassland;
            }
        }
    }
}
