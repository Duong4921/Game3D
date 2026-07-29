using System.Collections.Generic;
using UnityEngine;

public class Lab7_Ex1_ObjectPool : MonoBehaviour
{
    public static Lab7_Ex1_ObjectPool Instance;

    public GameObject bulletPrefab;
    public int poolSize = 20;

    private List<GameObject> _bulletPool;

    void Awake()
    {
        Instance = this;
        _bulletPool = new List<GameObject>();

        // Khởi tạo sẵn một lượng đạn và tắt chúng đi
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, transform);
            bullet.SetActive(false);
            _bulletPool.Add(bullet);
        }
    }

    // Lấy đạn từ Pool thay vì Instantiate
    public GameObject GetBullet()
    {
        foreach (GameObject bullet in _bulletPool)
        {
            if (!bullet.activeInHierarchy)
            {
                bullet.SetActive(true);
                return bullet;
            }
        }

        // Tùy chọn: Nếu hết đạn trong Pool thì có thể tạo thêm (hoặc không)
        GameObject newBullet = Instantiate(bulletPrefab, transform);
        newBullet.SetActive(true);
        _bulletPool.Add(newBullet);
        return newBullet;
    }

    // Thay vì Destroy, ta trả đạn về Pool
    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
    }
}
