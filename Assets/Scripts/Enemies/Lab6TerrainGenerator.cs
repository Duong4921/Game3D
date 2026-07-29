using UnityEngine;

public class Lab6TerrainGenerator : MonoBehaviour
{
    [Header("--- THÔNG SỐ ĐỊA HÌNH ---")]
    [Tooltip("Độ thu phóng của Perlin Noise (Càng to đồi càng rộng)")]
    public float noiseScale = 20f;
    [Tooltip("Độ nhấp nhô của đồi núi (0 -> 1)")]
    [Range(0f, 1f)]
    public float noiseStrength = 0.1f;
    [Tooltip("Độ dốc của địa hình Bài 2")]
    public float gradientStrength = 1.0f;

    [Header("--- BÀI 3: TRỒNG CÂY ---")]
    public GameObject[] treePrefabs;
    public int numberOfTrees = 100;

    // Bài tập 1: Thiết kế rừng cây với núi tuyết
    public void AddPerlinNoise(Terrain terrain)
    {
        int res = terrain.terrainData.heightmapResolution;
        float[,] heights = terrain.terrainData.GetHeights(0, 0, res, res);

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float xCoord = (float)x / res * noiseScale;
                float yCoord = (float)y / res * noiseScale;
                
                // Thêm noise, đảm bảo kết quả trong [0,1]
                heights[x, y] = Mathf.Clamp01(heights[x, y] + Mathf.PerlinNoise(xCoord, yCoord) * noiseStrength);
            }
        }

        terrain.terrainData.SetHeights(0, 0, heights);
    }

    // Bài tập 2: Thiết kế rừng cây có độ dốc
    public void SetLinearGradientWithPerlin(Terrain terrain)
    {
        int res = terrain.terrainData.heightmapResolution;
        float[,] heights = new float[res, res];

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                // Linear Gradient theo trục X (có thể đổi sang Y hoặc phối hợp cả hai)
                float gradient = (float)x / (res - 1) * gradientStrength;
                
                // Thêm Perlin Noise cho tự nhiên
                float xCoord = (float)x / res * noiseScale;
                float yCoord = (float)y / res * noiseScale;
                float noise = Mathf.PerlinNoise(xCoord, yCoord) * noiseStrength;
                
                // Tổng hợp lại
                heights[x, y] = Mathf.Clamp01(gradient + noise);
            }
        }

        terrain.terrainData.SetHeights(0, 0, heights);
    }

    // Bài tập 3: Trồng rừng
    public void SpawnTrees(Terrain terrain)
    {
        if (treePrefabs == null || treePrefabs.Length == 0)
        {
            Debug.LogWarning("Bạn chưa gán các Prefab Cây vào danh sách Tree Prefabs!");
            return;
        }

        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        // Xóa cây cũ (để tránh mọc đè lên nhau mỗi lần bấm)
        foreach (Transform child in transform)
        {
            DestroyImmediate(child.gameObject);
        }

        int treeCount = 0;
        for (int i = 0; i < numberOfTrees; i++)
        {
            float randomX = Random.Range(0, terrainData.size.x);
            float randomZ = Random.Range(0, terrainData.size.z);

            // Tìm độ cao y của mặt đất tại (X, Z) để cắm cây
            float yPos = terrain.SampleHeight(new Vector3(randomX, 0, randomZ) + terrainPos);
            Vector3 spawnPos = new Vector3(randomX, yPos, randomZ) + terrainPos;

            GameObject randomTreePrefab = treePrefabs[Random.Range(0, treePrefabs.Length)];

            if (randomTreePrefab != null)
            {
                GameObject tree = Instantiate(randomTreePrefab, spawnPos, Quaternion.Euler(0, Random.Range(0, 360), 0));
                tree.transform.SetParent(this.transform);
                treeCount++;
            }
        }
        Debug.Log($"Đã cắm xong {treeCount} cây lên bản đồ!");
    }

    // Tiện ích: San phẳng map
    public void FlattenTerrain(Terrain terrain)
    {
        TerrainData terrainData = terrain.terrainData;
        int res = terrainData.heightmapResolution;
        terrainData.SetHeights(0, 0, new float[res, res]);
        
        foreach (Transform child in transform)
        {
            DestroyImmediate(child.gameObject);
        }
    }
}
