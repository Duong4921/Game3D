using UnityEngine;

public class Lab6_Ex1_PerlinTerrain : MonoBehaviour
{
    public Terrain terrain;
    public float scale = 20f;
    public float heightMultiplier = 0.1f;

    void Start()
    {
        if (terrain == null) terrain = GetComponent<Terrain>();
        GenerateTerrain();
    }

    // Có thể gắn vào Editor Button hoặc chạy ở Start
    public void GenerateTerrain()
    {
        if (terrain == null || terrain.terrainData == null) return;

        TerrainData terrainData = terrain.terrainData;
        int width = terrainData.heightmapResolution;
        int height = terrainData.heightmapResolution;

        float[,] heights = terrainData.GetHeights(0, 0, width, height);

        // Sinh độ cao dùng Perlin Noise kết hợp Gradient dốc
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Tính toán Perlin Noise
                float xCoord = (float)x / width * scale;
                float yCoord = (float)y / height * scale;
                float perlinValue = Mathf.PerlinNoise(xCoord, yCoord);

                // Thêm độ dốc dọc theo trục X (Linear Gradient)
                float slope = (float)x / width; 
                
                // Kết hợp hai giá trị lại (đảm bảo giá trị nằm trong khoảng 0-1)
                heights[x, y] = (perlinValue * 0.5f + slope * 0.5f) * heightMultiplier;
            }
        }

        // Cập nhật lại mảng độ cao cho Terrain
        terrainData.SetHeights(0, 0, heights);
        Debug.Log("Đã tạo xong địa hình Perlin Noise!");
    }
}
