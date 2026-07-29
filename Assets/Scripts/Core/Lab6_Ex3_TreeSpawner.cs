using UnityEngine;

public class Lab6_Ex3_TreeSpawner : MonoBehaviour
{
    public Terrain terrain;
    public GameObject[] treePrefabs;
    public int numberOfTrees = 100;

    void Start()
    {
        if (terrain == null) terrain = GetComponent<Terrain>();
        SpawnTrees();
    }

    public void SpawnTrees()
    {
        if (terrain == null || treePrefabs.Length == 0) return;

        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        for (int i = 0; i < numberOfTrees; i++)
        {
            // Sinh ngẫu nhiên toạ độ X và Z trong khoảng kích thước của Terrain
            float randomX = Random.Range(0, terrainData.size.x);
            float randomZ = Random.Range(0, terrainData.size.z);

            // Tính toán độ cao Y thực tế tại vị trí (X, Z) đó
            float y = terrain.SampleHeight(new Vector3(randomX, 0, randomZ) + terrainPos);
            Vector3 spawnPosition = new Vector3(randomX, y, randomZ) + terrainPos;

            // Chọn ngẫu nhiên 1 loại cây
            GameObject selectedTree = treePrefabs[Random.Range(0, treePrefabs.Length)];

            // Instantiate cây
            Instantiate(selectedTree, spawnPosition, Quaternion.identity, transform);
        }

        Debug.Log($"Đã trồng ngẫu nhiên {numberOfTrees} cây lên địa hình!");
    }
}
