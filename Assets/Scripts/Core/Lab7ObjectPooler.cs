using System.Collections.Generic;
using UnityEngine;

public class Lab7ObjectPooler : MonoBehaviour
{
    // Cấu trúc Singleton để các Script khác dễ dàng gọi
    public static Lab7ObjectPooler Instance;

    // Kho chứa: Key là Prefab gốc, Value là hàng đợi chứa các Object tạo ra từ Prefab đó
    private Dictionary<GameObject, Queue<GameObject>> poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Hàm dùng chung để "mượn" bất kỳ Object nào từ Kho (Đạn, Hiệu ứng nổ, Quái vật...)
    /// Thay thế hoàn toàn cho Instantiate
    /// </summary>
    public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;

        // Nếu kho của Prefab này chưa từng tồn tại, tạo kho mới
        if (!poolDictionary.ContainsKey(prefab))
        {
            poolDictionary[prefab] = new Queue<GameObject>();
        }

        // Kiểm tra xem Object xếp hàng đầu tiên có đang "rảnh" không (đang tắt)
        if (poolDictionary[prefab].Count > 0)
        {
            GameObject peekObj = poolDictionary[prefab].Peek();
            if (peekObj != null && !peekObj.activeInHierarchy)
            {
                // Rút nó ra khỏi kho
                GameObject objectToSpawn = poolDictionary[prefab].Dequeue();
                
                // Khôi phục lại tọa độ và bật nó lên
                objectToSpawn.transform.position = position;
                objectToSpawn.transform.rotation = rotation;
                objectToSpawn.SetActive(true);
                
                // Nhét lại xuống đít hàng đợi để dùng xoay vòng cho những lần sau
                poolDictionary[prefab].Enqueue(objectToSpawn);
                
                return objectToSpawn;
            }
        }

        // Nếu kho trống rỗng hoặc mọi Object đều đang bận (đang bay/hiển thị) 
        // -> Đẻ thêm 1 Object mới để nới rộng Kho (Tự động mở rộng)
        GameObject newObj = Instantiate(prefab, position, rotation);
        poolDictionary[prefab].Enqueue(newObj);
        return newObj;
    }
}
