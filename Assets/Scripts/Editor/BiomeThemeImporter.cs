using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

namespace MiniCiv.Editor
{
    public class BiomeThemeImporter : EditorWindow
    {
        private string prefabFolderPath = "Assets/Prefab/Terrain";
        private string themeSavePath = "Assets/Resources/MiniCivData/Themes/DefaultTheme.asset";

        [MenuItem("MiniCiv/Biome Theme Generator")]
        public static void ShowWindow()
        {
            GetWindow<BiomeThemeImporter>("Biome Theme");
        }

        void OnGUI()
        {
            GUILayout.Label("Đóng gói 70+ Địa hình vào Biome Theme", EditorStyles.boldLabel);
            
            prefabFolderPath = EditorGUILayout.TextField("Thư mục Prefab:", prefabFolderPath);
            themeSavePath = EditorGUILayout.TextField("Đường dẫn lưu Theme:", themeSavePath);

            if (GUILayout.Button("QUÉT VÀ ĐÓNG GÓI"))
            {
                RunGenerator();
            }
        }

        private void RunGenerator()
        {
            string dir = Path.GetDirectoryName(themeSavePath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            CivBiomeTheme theme = AssetDatabase.LoadAssetAtPath<CivBiomeTheme>(themeSavePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<CivBiomeTheme>();
                AssetDatabase.CreateAsset(theme, themeSavePath);
            }

            // Xóa rỗng các danh sách cũ
            theme.waterPrefabs.Clear();
            theme.grassPrefabs.Clear();
            theme.forestPrefabs.Clear();
            theme.mountainPrefabs.Clear();
            theme.sandPrefabs.Clear();
            theme.dirtPrefabs.Clear();

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { prefabFolderPath });
            int count = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(path).ToLower();

                // Bỏ qua công trình nhân tạo (sẽ do Improvement lo)
                if (IsArtificialImprovement(fileName)) continue;

                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null) continue;

                if (fileName.Contains("water")) theme.waterPrefabs.Add(prefab);
                else if (fileName.Contains("sand")) theme.sandPrefabs.Add(prefab);
                else if (fileName.Contains("stone") || fileName.Contains("mountain")) theme.mountainPrefabs.Add(prefab);
                else if (fileName.Contains("dirt")) theme.dirtPrefabs.Add(prefab);
                else if (fileName.Contains("forest")) theme.forestPrefabs.Add(prefab);
                else if (fileName.Contains("grass")) theme.grassPrefabs.Add(prefab);
                
                count++;
            }

            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"<color=green>[Biome Theme]</color> Hoàn tất! Đã gom {count} Prefabs vào file DefaultTheme.");
        }

        private bool IsArtificialImprovement(string name)
        {
            string[] improvements = { "bridge", "building", "unit", "farm", "mine", "path", "mill", "market" };
            foreach (var kw in improvements)
            {
                if (name.Contains(kw)) return true;
            }
            return false;
        }
    }
}
