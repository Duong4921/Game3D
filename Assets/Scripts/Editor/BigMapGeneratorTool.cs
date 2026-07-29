using UnityEngine;
using UnityEditor;
using RedBjorn.ProtoTiles;
using System.Collections.Generic;

namespace MiniCiv.Editor
{
    public class BigMapGeneratorTool : EditorWindow
    {
        [MenuItem("MiniCiv/Create Big Map Settings")]
        public static void CreateBigMap()
        {
            // 1. Tìm bản gốc
            string sourcePath = "Assets/RedBjorn/ProtoTiles/Examples/Levels/Hex/ExampleHexScene_MapHex.asset";
            string destPath = "Assets/Resources/MiniCivData/BigMapSettings.asset";

            if (!System.IO.Directory.Exists("Assets/Resources/MiniCivData"))
            {
                System.IO.Directory.CreateDirectory("Assets/Resources/MiniCivData");
            }

            // 2. Copy file
            AssetDatabase.CopyAsset(sourcePath, destPath);
            MapSettings newMap = AssetDatabase.LoadAssetAtPath<MapSettings>(destPath);

            if (newMap == null)
            {
                Debug.LogError("Không thể copy MapSettings!");
                return;
            }

            // 3. Đúc Hex Grid bằng Toán học (Radius = 50)
            int radius = 50;
            newMap.Tiles = new List<TileData>();
            string defaultPresetId = newMap.Presets.Count > 0 ? newMap.Presets[0].Id : "";

            for (int x = -radius; x <= radius; x++)
            {
                int y1 = Mathf.Max(-radius, -x - radius);
                int y2 = Mathf.Min(radius, -x + radius);
                for (int y = y1; y <= y2; y++)
                {
                    int z = -x - y;
                    Vector3Int pos = new Vector3Int(x, y, z);

                    TileData tile = new TileData
                    {
                        TilePos = pos,
                        Id = defaultPresetId,
                        PrefabIndex = 0,
                        MovableArea = 0,
                        SideHeight = new float[6] { 0, 0, 0, 0, 0, 0 }
                    };
                    newMap.Tiles.Add(tile);
                }
            }

            EditorUtility.SetDirty(newMap);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 4. Gắn tự động vào CivMapGenerator
            CivMapGenerator generator = FindFirstObjectByType<CivMapGenerator>();
            if (generator != null)
            {
                generator.rbMapSettings = newMap;
                generator.mapRadius = radius;
                EditorUtility.SetDirty(generator);
                Debug.Log($"<color=green>[Thành công]</color> Đã tạo BigMapSettings ({newMap.Tiles.Count} ô) và cắm vào Map Generator!");
            }
        }
    }
}
