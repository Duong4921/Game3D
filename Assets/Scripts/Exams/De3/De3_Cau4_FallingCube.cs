// Gắn script này vào: Prefab Khối vuông (Cube) sẽ được thả rơi. Đảm bảo Prefab có Rigidbody
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class De3_Cau4_FallingCube : MonoBehaviour
{
    public De3_Cau4_CubePool poolManager;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
    }

    void OnEnable()
    {
        rb.linearVelocity = Vector3.zero; // Reset vận tốc khi rơi
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Kiểm tra xem có chạm đất không (hoặc có thể kiểm tra tag "Ground")
        if (poolManager != null)
        {
            poolManager.ReturnCube(gameObject);
        }
    }
}
