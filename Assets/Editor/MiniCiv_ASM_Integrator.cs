using UnityEngine;
using UnityEditor;
using Fusion;
using UnityEditor.SceneManagement;
using UnityEngine.UI;

namespace MiniCiv.Editor
{
    public class MiniCiv_ASM_Integrator
    {
        [MenuItem("Tools/Tích hợp Lab vào ASM Scene")]
        public static void Integrate()
        {
            // 1. Mở Scene ASM
            string scenePath = "Assets/Scenes/Demos/ASM.unity";
            var scene = EditorSceneManager.OpenScene(scenePath);

            // 2. Mạng (Lab 1 & 2)
            MiniCiv_NetworkManager myNM = null;
            GameObject nmGo = GameObject.Find("[NetworkManager]");
            if (nmGo == null)
            {
                nmGo = new GameObject("[NetworkManager]");
                var runner = nmGo.AddComponent<NetworkRunner>();
                runner.ProvideInput = true;
                myNM = nmGo.AddComponent<MiniCiv_NetworkManager>();
            }
            else
            {
                myNM = nmGo.GetComponent<MiniCiv_NetworkManager>();
                // Nếu lần chạy trước lỡ gắn NetworkObject vào NetworkManager thì phải tháo ra
                var oldNo = nmGo.GetComponent<NetworkObject>();
                if (oldNo != null)
                {
                    GameObject.DestroyImmediate(oldNo, true);
                }
            }

            // Tách riêng ChatManager ra một GameObject khác để tránh đụng độ NetworkRunner
            GameObject chatGo = GameObject.Find("[ChatManager]");
            if (chatGo == null)
            {
                chatGo = new GameObject("[ChatManager]");
                chatGo.AddComponent<NetworkObject>();
                chatGo.AddComponent<MiniCiv_ChatManager>();
            }

            // Tìm Prefab lính
            string prefabPath = "Assets/Prefabs/Characters/MaleCharacterPolyart.prefab";
                GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                
                if (prefabAsset != null)
                {
                    // Tạo một bản sao (Instance) tạm thời vào Scene để sửa
                    GameObject prefabInstance = (GameObject)PrefabUtility.InstantiatePrefab(prefabAsset);

                    if (prefabInstance.GetComponent<NetworkObject>() == null)
                    {
                        prefabInstance.AddComponent<NetworkObject>();
                        prefabInstance.AddComponent<NetworkTransform>();
                    }

                    // Tự động code ra cái Thanh Máu nổi (Lab 6)
                    if (prefabInstance.GetComponentInChildren<CivHealthBar>(true) == null)
                    {
                        GameObject canvasGo = new GameObject("HealthCanvas");
                        canvasGo.transform.SetParent(prefabInstance.transform);
                        canvasGo.transform.localPosition = new Vector3(0, 2.5f, 0); // Lơ lửng trên đầu
                        var canvas = canvasGo.AddComponent<Canvas>();
                        canvas.renderMode = RenderMode.WorldSpace;
                        var rt = canvasGo.GetComponent<RectTransform>();
                        rt.sizeDelta = new Vector2(1.5f, 0.2f);
                        
                        GameObject barGo = new GameObject("Fill");
                        barGo.transform.SetParent(canvasGo.transform, false);
                        var barImg = barGo.AddComponent<Image>();
                        barImg.color = Color.red;
                        var barRt = barGo.GetComponent<RectTransform>();
                        barRt.anchorMin = Vector2.zero; barRt.anchorMax = Vector2.one;
                        barRt.sizeDelta = Vector2.zero; barRt.localPosition = Vector3.zero;

                        var hb = canvasGo.AddComponent<CivHealthBar>();
                        hb.unit = prefabInstance.GetComponent<CivUnit>();
                        hb.fillImage = barImg;
                    }

                    // Lưu ngược lại thay đổi vào file Prefab gốc
                    PrefabUtility.SaveAsPrefabAsset(prefabInstance, prefabPath);
                    
                    // Gán vào biến playerCommanderPrefab
                    myNM.playerCommanderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath).GetComponent<NetworkObject>();
                    
                    // Xóa bản sao tạm thời đi cho đỡ rác Scene
                    GameObject.DestroyImmediate(prefabInstance);
                }

            // 3. PlayFab (Lab 8)
            GameObject pfGo = GameObject.Find("[PlayFabManager]");
            if (pfGo == null)
            {
                pfGo = new GameObject("[PlayFabManager]");
                pfGo.AddComponent<MiniCiv_PlayFabManager>();
            }

            // Xóa con lính cũ (Warrior) trên map vì giờ sẽ tự spawn qua mạng
            GameObject oldWarrior = GameObject.Find("Warrior");
            if (oldWarrior != null)
            {
                GameObject.DestroyImmediate(oldWarrior);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            
            Debug.Log("<color=green>TÍCH HỢP THÀNH CÔNG!</color> Đã tự động cài đặt Network, PlayFab, Chat và sửa Prefab Lính vào Scene ASM.");
        }
    }
}
