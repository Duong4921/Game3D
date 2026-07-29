// Gắn script này vào: Một GameObject trống đóng vai trò làm Trạm tạo đạn (Ví dụ: BulletPoolManager)
using System.Collections.Generic;
using UnityEngine;

public class De1_Cau4_ObjectPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int poolSize = 10;
    
    private Queue<GameObject> bulletPool = new Queue<GameObject>();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab, transform);
            obj.SetActive(false);
            bulletPool.Enqueue(obj);
            
            // Assign pool reference to bullet
            De1_Cau4_Bullet bulletScript = obj.GetComponent<De1_Cau4_Bullet>();
            if (bulletScript != null)
            {
                bulletScript.poolManager = this;
            }
        }
    }

    public GameObject GetBullet(Vector3 position, Quaternion rotation)
    {
        if (bulletPool.Count > 0)
        {
            GameObject obj = bulletPool.Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            return obj;
        }
        else
        {
            // Expand pool if needed
            GameObject obj = Instantiate(bulletPrefab, position, rotation);
            De1_Cau4_Bullet bulletScript = obj.GetComponent<De1_Cau4_Bullet>();
            if (bulletScript != null)
            {
                bulletScript.poolManager = this;
            }
            return obj;
        }
    }

    public void ReturnBullet(GameObject obj)
    {
        obj.SetActive(false);
        bulletPool.Enqueue(obj);
    }
}
