using UnityEngine;
using UnityEditor;

namespace MiniCiv.EditorTools
{
    public class UnityChanShaderUpgrader
    {
        // Tạo một nút bấm trên thanh Menu của Unity
        [MenuItem("MiniCiv/Giải cứu Unity-Chan (Upgrade to UTS3)")]
        public static void UpgradeShaders()
        {
            // Tìm Shader UTS3 chuẩn của gói Unity Toon Shader
            Shader utsShader = Shader.Find("Toon/Toon");
            if (utsShader == null)
            {
                Debug.LogError("<color=red>[Lỗi]</color> Chưa tìm thấy Shader 'Toon/Toon'. Bạn hãy kiểm tra xem đã cài package 'com.unity.toonshader' thành công chưa nhé!");
                return;
            }

            // Quét toàn bộ Material nằm trong thư mục unity-chan!
            string folderPath = "Assets/unity-chan!";
            string[] guids = AssetDatabase.FindAssets("t:Material", new[] { folderPath });

            int count = 0;
            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
                
                if (mat != null && mat.shader.name != utsShader.name)
                {
                    // 1. Sao lưu Texture và Màu cũ
                    Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
                    Color color = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;

                    // 2. Đổi Shader sang UTS3
                    mat.shader = utsShader;

                    // 3. Gán lại Texture vào đúng "khe cắm" của UTS3 để lấy lại hiệu ứng Anime
                    if (mainTex != null)
                    {
                        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
                        
                        // Áp Texture gốc vào luôn cho các lớp bóng râm (Shade) để nhìn tự nhiên hơn
                        if (mat.HasProperty("_1st_ShadeMap")) mat.SetTexture("_1st_ShadeMap", mainTex);
                        if (mat.HasProperty("_2nd_ShadeMap")) mat.SetTexture("_2nd_ShadeMap", mainTex);
                    }

                    // Tắt một số hiệu ứng phản quang (Specular) rườm rà của UTS3 để da và tóc lì (matte) hơn, chuẩn anime 2D
                    if (mat.HasProperty("_Is_SpecularToHighColor")) mat.SetFloat("_Is_SpecularToHighColor", 0);

                    EditorUtility.SetDirty(mat);
                    count++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"<color=green>[Thành công]</color> Đã giải cứu thành công {count} bộ quần áo/tóc tai của Unity-Chan sang hệ URP Toon Shader!");
        }
    }
}
