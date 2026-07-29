// Gắn script này vào: Prefab Viên Đạn (Bullet). Đảm bảo Prefab này có gắn component Rigidbody
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class De1_Cau4_Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 3f;
    public De1_Cau4_ObjectPool poolManager;

    private Rigidbody rb;
    private Coroutine lifetimeCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false; // Đạn thường không bị ảnh hưởng bởi trọng lực ban đầu
    }

    void OnEnable()
    {
        // Khi đạn được lấy ra từ Pool
        rb.linearVelocity = transform.forward * speed;
        lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
    }

    void OnDisable()
    {
        // Khi đạn được trả về Pool
        rb.linearVelocity = Vector3.zero;
        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
            lifetimeCoroutine = null;
        }
    }

    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);
        if (gameObject.activeInHierarchy && poolManager != null)
        {
            poolManager.ReturnBullet(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Va chạm mặt đất hoặc vật cản thì biến mất
        if (poolManager != null)
        {
            poolManager.ReturnBullet(gameObject);
        }
    }
}
