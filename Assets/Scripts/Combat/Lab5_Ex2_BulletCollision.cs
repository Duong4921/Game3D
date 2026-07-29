using UnityEngine;

public class Lab5_Ex2_BulletCollision : MonoBehaviour
{
    // Kéo thả Prefab chứa hệ thống hạt (VFX Graph hoặc Particle System) vào đây
    public GameObject explosionVfxPrefab;

    void OnCollisionEnter(Collision collision)
    {
        // Khi đạn chạm vào bất cứ vật gì (Tường, Quái, Đất...)
        if (explosionVfxPrefab != null)
        {
            // Sinh ra hiệu ứng nổ ngay tại vị trí va chạm
            Instantiate(explosionVfxPrefab, collision.contacts[0].point, Quaternion.identity);
        }

        // Hủy viên đạn
        Destroy(gameObject);
    }
}
