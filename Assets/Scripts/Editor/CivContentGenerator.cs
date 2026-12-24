using UnityEngine;
using UnityEditor;
using System.IO;

namespace MiniCiv
{
    public class CivContentGenerator : EditorWindow
    {
        [MenuItem("MiniCiv/3. Auto Generate Production Data")]
        public static void GenerateProductionData()
        {
            string folderPath = "Assets/Resources/MiniCivData/BuildableItems";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Tạo data cho Warrior
            string warriorPath = folderPath + "/Item_Warrior.asset";
            if (!File.Exists(warriorPath))
            {
                BuildableItemData warrior = ScriptableObject.CreateInstance<BuildableItemData>();
                warrior.itemName = "Warrior";
                warrior.itemType = BuildableType.MilitaryUnit;
                warrior.productionCost = 15;
                
                // Lấy prefab từ CivMapGenerator
                CivMapGenerator gen = Object.FindFirstObjectByType<CivMapGenerator>();
                if (gen != null && gen.playerWarriorPrefab != null) warrior.unitPrefab = gen.playerWarriorPrefab;

                AssetDatabase.CreateAsset(warrior, warriorPath);
            }

            // Tạo data cho Settler
            string settlerPath = folderPath + "/Item_Settler.asset";
            if (!File.Exists(settlerPath))
            {
                BuildableItemData settler = ScriptableObject.CreateInstance<BuildableItemData>();
                settler.itemName = "Settler";
                settler.itemType = BuildableType.CivilianUnit;
                settler.productionCost = 25;
                
                CivMapGenerator gen = Object.FindFirstObjectByType<CivMapGenerator>();
                if (gen != null && gen.playerSettlerPrefab != null) settler.unitPrefab = gen.playerSettlerPrefab;

                AssetDatabase.CreateAsset(settler, settlerPath);
            }

            // Tạo data cho Worker
            string workerPath = folderPath + "/Item_Worker.asset";
            if (!File.Exists(workerPath))
            {
                BuildableItemData worker = ScriptableObject.CreateInstance<BuildableItemData>();
                worker.itemName = "Worker";
                worker.itemType = BuildableType.CivilianUnit;
                worker.productionCost = 10;
                
                CivMapGenerator gen = Object.FindFirstObjectByType<CivMapGenerator>();
                if (gen != null && gen.playerWorkerPrefab != null) worker.unitPrefab = gen.playerWorkerPrefab;

                AssetDatabase.CreateAsset(worker, workerPath);
            }

            // Tự động Add Collider cho City Prefab
            CivMapGenerator generator = Object.FindFirstObjectByType<CivMapGenerator>();
            if (generator != null && generator.cityPrefab != null)
            {
                string cityAssetPath = AssetDatabase.GetAssetPath(generator.cityPrefab);
                if (!string.IsNullOrEmpty(cityAssetPath))
                {
                    GameObject cityContents = PrefabUtility.LoadPrefabContents(cityAssetPath);
                    if (cityContents.GetComponent<Collider>() == null)
                    {
                        var col = cityContents.AddComponent<BoxCollider>();
                        col.center = new Vector3(0, 1f, 0);
                        col.size = new Vector3(1.5f, 2f, 1.5f);
                    }
                    if (cityContents.GetComponent<Fusion.NetworkObject>() == null)
                    {
                        cityContents.AddComponent<Fusion.NetworkObject>();
                        Debug.Log("<color=green>Đã tự động gắn NetworkObject cho City Prefab!</color>");
                    }
                    
                    PrefabUtility.SaveAsPrefabAsset(cityContents, cityAssetPath);
                    PrefabUtility.UnloadPrefabContents(cityContents);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("<color=cyan>Đã tạo xong Data đẻ lính! (Nằm trong Assets/Resources/MiniCivData/BuildableItems)</color>");
        }
    }
}
