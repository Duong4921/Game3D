using System.Collections;
using UnityEngine;

public class Lab1_Ex1_Spawner : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public int maxObjects = 10;
    public Vector3 spawnAreaSize = new Vector3(10, 0, 10);

    private int currentCount = 0;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (currentCount < maxObjects)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
                Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2),
                Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
            );
            
            // Dịch chuyển theo vị trí của Spawner
            randomPos += transform.position;

            if (prefabToSpawn != null)
            {
                Instantiate(prefabToSpawn, randomPos, Quaternion.identity);
                currentCount++;
            }
            else
            {
                Debug.LogWarning("Chưa gán Prefab cho Spawner!");
                yield break;
            }

            yield return new WaitForSeconds(2f);
        }
    }
}
