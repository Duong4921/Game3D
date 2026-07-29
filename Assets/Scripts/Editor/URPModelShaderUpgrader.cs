using UnityEngine;
using UnityEditor;

namespace MiniCiv.EditorTools
{
    public class URPModelShaderUpgrader
    {
        [MenuItem("MiniCiv/Sửa lỗi Lính màu tím (RPG Hero & SazenGames)")]
        public static void UpgradeShaders()
        {
            // Tìm Shader mặc định của URP
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("<color=red>[Lỗi]</color> Không tìm thấy Shader 'Universal Render Pipeline/Lit'!");
                return;
            }

            // Quét trong cả 2 thư mục tài nguyên lính
            string[] folders = new string[] { "Assets/RPG Tiny Hero Duo", "Assets/SazenGames" };
            
            int count = 0;
            foreach (string folderPath in folders)
            {
                // Kiểm tra xem thư mục có tồn tại không trước khi quét
                if (!AssetDatabase.IsValidFolder(folderPath)) continue;

                string[] guids = AssetDatabase.FindAssets("t:Material", new[] { folderPath });

                foreach (string guid in guids)
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
                    
                    if (mat != null && mat.shader.name != urpLit.name)
                    {
                        // Lấy các thuộc tính cũ
                        Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                        Color color = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;

                        // Đổi sang URP
                        mat.shader = urpLit;

                        // Gán lại Texture và Màu cho đúng Slot mới của URP
                        if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);

                        EditorUtility.SetDirty(mat);
                        count++;
                    }
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"<color=green>[Thành công]</color> Đã nâng cấp thành công {count} Materials của 2 gói lính sang chuẩn URP! Lính đã hết bị tím.");
        }
    }
}
