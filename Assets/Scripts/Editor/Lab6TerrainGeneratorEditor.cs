using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Lab6TerrainGenerator))]
public class Lab6TerrainGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        Lab6TerrainGenerator generator = (Lab6TerrainGenerator)target;
        
        // Tự động tìm cục Terrain đính kèm trên cùng GameObject
        Terrain terrain = generator.GetComponent<Terrain>();

        if (terrain == null)
        {
            EditorGUILayout.HelpBox("Script này bắt buộc phải được gắn vào một GameObject có chứa component Terrain!", MessageType.Error);
            return;
        }

        GUILayout.Space(20);
        EditorGUILayout.LabelField("--- CÔNG CỤ TẠO MAP TỰ ĐỘNG ---", EditorStyles.boldLabel);

        if (GUILayout.Button("1. Tạo Núi (Perlin Noise)", GUILayout.Height(30)))
        {
            generator.AddPerlinNoise(terrain);
        }

        if (GUILayout.Button("2. Tạo Sườn Dốc (Gradient + Noise)", GUILayout.Height(30)))
        {
            generator.SetLinearGradientWithPerlin(terrain);
        }

        GUILayout.Space(10);

        if (GUILayout.Button("3. Trồng Cây (Spawn Ngẫu Nhiên)", GUILayout.Height(30)))
        {
            generator.SpawnTrees(terrain);
        }

        GUILayout.Space(20);

        GUI.backgroundColor = Color.red;
        if (GUILayout.Button("XÓA SẠCH (Làm phẳng Terrain)", GUILayout.Height(30)))
        {
            if (EditorUtility.DisplayDialog("Cảnh báo", "Bạn có chắc chắn muốn san phẳng toàn bộ địa hình và chặt hết cây không?", "San phẳng", "Hủy"))
            {
                generator.FlattenTerrain(terrain);
            }
        }
    }
}
