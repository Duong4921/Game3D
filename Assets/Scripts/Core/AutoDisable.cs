using UnityEngine;

public class AutoDisable : MonoBehaviour
{
    [Tooltip("Thời gian hiệu ứng nổ tồn tại (giây) trước khi biến mất")]
    public float lifeTime = 2f;

    void OnEnable()
    {
        // Mỗi lần bật lên (khi lấy từ kho hoặc Instantiate ra), hẹn giờ tắt nó đi
        Invoke("DisableSelf", lifeTime);
    }

    void OnDisable()
    {
        // Đề phòng trường hợp lỗi đếm ngược
        CancelInvoke("DisableSelf");
    }

    void DisableSelf()
    {
        // Nếu có Hệ thống Pool -> Tắt nó đi để trả về kho
        if (Lab7ObjectPooler.Instance != null)
        {
            gameObject.SetActive(false);
        }
        else // Nếu quên dùng Pool -> Xóa luôn để tránh tràn RAM
        {
            Destroy(gameObject);
        }
    }
}
