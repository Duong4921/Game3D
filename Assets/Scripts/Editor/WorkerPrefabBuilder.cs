using UnityEngine;
using UnityEditor;

namespace MiniCiv.Editor
{
    public class WorkerPrefabBuilder : EditorWindow
    {
        [MenuItem("MiniCiv/Auto-Build Worker Prefabs")]
        public static void BuildPrefabs()
        {
            string baseModelPath = "Assets/Kevin Iglesias/Human Animations/Unity Demo Scenes/Human Crafting Animations/Prefabs/Characters/HumanM_CrafterVillager.prefab";
            GameObject baseModel = AssetDatabase.LoadAssetAtPath<GameObject>(baseModelPath);

            if (baseModel == null)
            {
                Debug.LogError("<color=red>[Lỗi]</color> Không tìm thấy model của Kevin Iglesias. Vui lòng kiểm tra lại đường dẫn: " + baseModelPath);
                return;
            }

            string saveDir = "Assets/Resources/MiniCivPrefabs";

            // 1. Đúc Player Worker (Xanh)
            CreateWorkerPrefab(baseModel, "Player Worker", 0, saveDir);
            
            // 2. Đúc AI Worker (Đỏ)
            CreateWorkerPrefab(baseModel, "AI Worker", 1, saveDir);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 3. Tự động tìm Map Generator trong Scene và cắm phích
            CivMapGenerator generator = FindFirstObjectByType<CivMapGenerator>();
            if (generator != null)
            {
                generator.playerWorkerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{saveDir}/Player Worker.prefab");
                generator.aiWorkerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{saveDir}/AI Worker.prefab");
                EditorUtility.SetDirty(generator);
                Debug.Log("<color=cyan>[Tự động hóa]</color> Đã cắm thành công 2 Prefab Worker vào Map Generator!");
            }
            else
            {
                Debug.LogWarning("<color=yellow>[Cảnh báo]</color> Không tìm thấy Map Generator trong Scene để gán tự động. Bạn cần tự kéo tay!");
            }

            Debug.Log($"<color=green>[Thành công]</color> Đã đúc xong 2 con Worker tại {saveDir}!");
        }

        private static void CreateWorkerPrefab(GameObject baseModel, string name, int factionId, string saveDir)
        {
            if (!System.IO.Directory.Exists(saveDir)) System.IO.Directory.CreateDirectory(saveDir);

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(baseModel);
            instance.name = name;

            // Gắn não CivUnit
            CivUnit unit = instance.AddComponent<CivUnit>();
            unit.factionId = factionId;
            unit.unitType = UnitType.Worker;
            unit.maxMovementPoints = 3;
            unit.currentMP = 3;
            unit.anim = instance.GetComponent<Animator>();
            
            // Tạm thời lấy cái gậy đập lúa của model làm Node xoay
            unit.rotationNode = instance.transform;
            
            // Gắn Collider để bạn click chuột trúng được nó
            CapsuleCollider col = instance.AddComponent<CapsuleCollider>();
            col.height = 2f;
            col.radius = 0.5f;
            col.center = new Vector3(0, 1f, 0);

            // Tùy biến màu áo (Material) để phân biệt AI và Player nếu muốn
            // Do model có nhiều cục mesh nên tạm thời bỏ qua phần tô màu áo.

            string prefabPath = $"{saveDir}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            DestroyImmediate(instance);
        }
    }
}
