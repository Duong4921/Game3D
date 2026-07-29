using UnityEngine;

public class Lab5Bullet : MonoBehaviour
{
    [Header("Cài đặt bay")]
    public float speed = 15f;
    public float lifeTime = 3f;
    public float lifeOverTime = 3f;
    bool flag = false;

    [Header("Hiệu ứng (Kéo thả VFX Graph Prefab vào đây)")]
    public GameObject explosionVfxPrefab;

    [Header("Âm thanh")]
    public AudioClip explosionSound;

    // Thay thế Start bằng OnEnable. 
    // Start chỉ chạy 1 lần lúc đẻ ra, còn OnEnable chạy mỗi lần đạn được lôi ra khỏi Kho
    void OnEnable()
    {
        // Khi viên đạn bay được một lúc mà không trúng ai -> Tự cất đi
        Invoke("DisableBullet", lifeTime);
        flag = false;
    }

    void OnDisable()
    {
        // Xóa lệnh hẹn giờ cất đạn nếu nó đã nổ trước đó
        CancelInvoke("DisableBullet");
    }

    // Hàm cất đạn thay vì Destroy
    void DisableBullet()
    {
        gameObject.SetActive(false);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (flag) return; // Phục hồi lệnh flag của bạn để tránh kẹt đạn nổ liên tục

        //Debug.Log($"<color=orange>[Lab5Bullet]</color> Xảy ra va chạm Trigger với: {other.gameObject.name}");
        
        // Lab 4: Gọi hàm đổi màu nếu đạn trúng quái vật
        Lab4_Ex3_EnemyAI_FSM enemy = other.GetComponent<Lab4_Ex3_EnemyAI_FSM>();
        if (enemy != null)
        {
            enemy.TakeDamage();
        }

        Explode();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (flag) return; // Phục hồi lệnh flag của bạn để tránh kẹt đạn nổ liên tục

        Debug.Log($"<color=orange>[Lab5Bullet]</color> Xảy ra va chạm vật lý với: {collision.gameObject.name}");
        
        // Lab 4: Gọi hàm đổi màu nếu đạn trúng quái vật
        Lab4_Ex3_EnemyAI_FSM enemy = collision.gameObject.GetComponent<Lab4_Ex3_EnemyAI_FSM>();
        if (enemy != null)
        {
            enemy.TakeDamage();
        }

        Explode();
    }

    private void Explode()
    {
        // 1. Sinh ra hiệu ứng nổ tại vị trí hiện tại (Cũng dùng luôn Pooling)
        if (explosionVfxPrefab != null)
        {
            if (Lab7ObjectPooler.Instance != null)
            {
                Lab7ObjectPooler.Instance.SpawnFromPool(explosionVfxPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
            }
            //Debug.Log("<color=green>[Lab5Bullet]</color> Đã sinh ra hiệu ứng Nổ VFX thành công!");
        }
        else
        {
            Debug.LogWarning("<color=red>[Lab5Bullet]</color> Chưa gán Prefab VFX Nổ vào biến explosionVfxPrefab trên thanh Inspector!");
        }

        // Kích hoạt tiếng nổ
        if (AudioManager.Instance != null && explosionSound != null)
        {
            AudioManager.Instance.PlaySFX(explosionSound, 0.8f);
        }

        // 2. Không được Destroy. Cất viên đạn lại vào kho!
        //DisableBullet();
        Invoke("DisableBullet", lifeOverTime);
        flag = true;
    }
}
