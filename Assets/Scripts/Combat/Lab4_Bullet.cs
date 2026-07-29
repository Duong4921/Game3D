using UnityEngine;

public class Lab4_Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;

    void Start()
    {
        // Tự động hủy viên đạn sau 3 giây để giải phóng bộ nhớ nếu nó bay hụt ra ngoài map
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // Viên đạn liên tục bay thẳng tới trước theo đúng hướng mà nòng súng đang chĩa vào
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    // Xử lý va chạm cơ bản (Giết quái)
    void OnTriggerEnter(Collider other)
    {
        // Nếu đạn đụng trúng Quái vật
        if (other.CompareTag("Enemy"))
        {
            // Tìm script FSM trên con quái (hoặc thư mục cha của nó) để gọi hàm nhấp nháy
            Lab4_Ex3_EnemyAI_FSM enemyAI = other.GetComponentInParent<Lab4_Ex3_EnemyAI_FSM>();
            if (enemyAI != null)
            {
                enemyAI.TakeDamage(); // Gọi hàm giật điện/chớp đỏ
            }
            
            // Xóa viên đạn đi
            Destroy(gameObject);
        }
    }
}
