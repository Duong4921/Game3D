using UnityEngine;

public class Lab4_Ex2_Turret : MonoBehaviour
{
    [Header("--- THÀNH PHẦN RỜI ---")]
    public Transform turretBody; 
    public Transform firePoint;
    public GameObject bulletPrefab;

    [Header("--- THÔNG SỐ CHIẾN ĐẤU ---")]
    public float turnSpeed = 10f;
    public float fireRate = 1f;

    [Header("--- ÂM THANH ---")]
    public AudioClip shootSound;

    private float _nextFireTime = 0f;
    private Transform _currentTarget = null;
    
    // Lưu lại góc quay mặc định ban đầu của súng
    private Quaternion _initialRotation;

    void Start()
    {
        if (turretBody != null)
        {
            _initialRotation = turretBody.rotation;
        }
    }

    // Đưa phần xoay súng và bắn vào Update để nó mượt mà hơn
    void Update()
    {
        if (turretBody != null)
        {
            // Kiểm tra nếu mục tiêu đã chết hoặc bị Destroy thì reset
            if (_currentTarget != null && !_currentTarget.gameObject.activeInHierarchy)
            {
                _currentTarget = null;
            }

            if (_currentTarget != null)
            {
                // Ngắm quái
                Vector3 direction = _currentTarget.position - turretBody.position;
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    turretBody.rotation = Quaternion.Slerp(turretBody.rotation, targetRotation, turnSpeed * Time.deltaTime);

                    // Khắc phục lỗi bắn trượt: Chỉ bắn khi nòng súng đã quay trúng mục tiêu (sai số < 10 độ)
                    if (Vector3.Angle(turretBody.forward, direction) <= 10f)
                    {
                        if (Time.time >= _nextFireTime)
                        {
                            Shoot();
                            _nextFireTime = Time.time + 1f / fireRate;
                        }
                    }
                }
            }
            else
            {
                // Quái biến mất -> Từ từ quay về tư thế đứng nghiêm ban đầu
                turretBody.rotation = Quaternion.Slerp(turretBody.rotation, _initialRotation, turnSpeed * Time.deltaTime);
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Nếu chưa có mục tiêu, thì khóa mục tiêu này lại. Tránh việc bị loạn khi có nhiều quái.
            if (_currentTarget == null)
            {
                _currentTarget = other.transform;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy") && other.transform == _currentTarget)
        {
            // Cắt mục tiêu, ép súng quay về trạng thái ban đầu
            _currentTarget = null;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        
        // Lab 5 Âm thanh: Phát tiếng nổ khi nhả đạn
        if (AudioManager.Instance != null && shootSound != null)
        {
            // Để âm lượng tầm 0.6 để không làm điếc tai người chơi khi có nhiều trụ súng cùng bắn
            AudioManager.Instance.PlaySFX(shootSound, 0.6f); 
        }

        // Lab 7 Tối ưu hóa: Lấy đạn từ Pool thay vì Instantiate
        if (Lab7ObjectPooler.Instance != null)
        {
            Lab7ObjectPooler.Instance.SpawnFromPool(bulletPrefab, firePoint.position, firePoint.rotation);
        }
        else
        {
            // Dự phòng nếu quên chưa gắn script Lab7ObjectPooler vào màn chơi
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}