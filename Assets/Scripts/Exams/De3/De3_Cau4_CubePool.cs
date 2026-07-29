// Gắn script này vào: GameObject trống (Spawner) dùng để thả Cube từ trên cao
using System.Collections.Generic;
using UnityEngine;

public class De3_Cau4_CubePool : MonoBehaviour
{
    public GameObject cubePrefab;
    public int poolSize = 20;
    public float spawnInterval = 1f;
    
    [Header("Spawn Area")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;
    public float spawnHeight = 15f;

    private Queue<GameObject> cubePool = new Queue<GameObject>();
    private float timer = 0f;

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(cubePrefab, transform);
            obj.SetActive(false);
            cubePool.Enqueue(obj);
            
            De3_Cau4_FallingCube cubeScript = obj.GetComponent<De3_Cau4_FallingCube>();
            if (cubeScript != null)
            {
                cubeScript.poolManager = this;
            }
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCube();
        }
    }

    private void SpawnCube()
    {
        if (cubePool.Count > 0)
        {
            GameObject obj = cubePool.Dequeue();
            
            float randomX = Random.Range(minX, maxX);
            float randomZ = Random.Range(minZ, maxZ);
            obj.transform.position = new Vector3(randomX, spawnHeight, randomZ);
            
            obj.SetActive(true);
        }
    }

    public void ReturnCube(GameObject obj)
    {
        obj.SetActive(false);
        cubePool.Enqueue(obj);
    }
}
