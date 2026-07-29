using UnityEngine;
using UnityEditor;
using RedBjorn.ProtoTiles;
using System.Collections.Generic;

namespace MiniCiv.Editor
{
    public class MapGeneratorRectTool : EditorWindow
    {
        [MenuItem("MiniCiv/Create Rect Map Settings (Cylindrical)")]
        public static void CreateRectMap()
        {
            string sourcePath = "Assets/RedBjorn/ProtoTiles/Examples/Levels/Hex/ExampleHexScene_MapHex.asset";
            string destPath = "Assets/Resources/MiniCivData/RectMapSettings.asset";

            if (!System.IO.Directory.Exists("Assets/Resources/MiniCivData"))
                System.IO.Directory.CreateDirectory("Assets/Resources/MiniCivData");

            AssetDatabase.CopyAsset(sourcePath, destPath);
            MapSettings newMap = AssetDatabase.LoadAssetAtPath<MapSettings>(destPath);

            if (newMap == null) return;

            // X từ -40 đến 39 (80 cột). Phải là số chẵn để wrap mép khít hoàn hảo.
            int widthCols = 40; 
            int heightRows = 25; 

            newMap.Tiles = new List<TileData>();
            string defaultId = newMap.Presets.Count > 0 ? newMap.Presets[0].Id : "";

            for (int x = -widthCols; x < widthCols; x++)
            {
                int y1 = -heightRows - (x >> 1);
                int y2 = heightRows - (x >> 1);
                for (int y = y1; y <= y2; y++)
                {
                    int z = -x - y;
                    Vector3Int pos = new Vector3Int(x, y, z);

                    TileData tile = new TileData
                    {
                        TilePos = pos,
                        Id = defaultId,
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

            CivMapGenerator gen = FindFirstObjectByType<CivMapGenerator>();
            if (gen != null)
            {
                gen.rbMapSettings = newMap;
                gen.mapRadius = 40; // Ghi chú: Dùng mapRadius như là Width/2
                EditorUtility.SetDirty(gen);
                Debug.Log($"<color=green>[Thành công]</color> Đã tạo RectMapSettings chữ nhật ({newMap.Tiles.Count} ô) và cắm vào Map Generator!");
            }
        }
    }
}
