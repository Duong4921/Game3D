using UnityEngine;

public class Lab3_Ex3_GateController : MonoBehaviour
{
    public float openAngle = 90f;
    public float openSpeed = 2f;
    
    private bool _isOpening = false;
    private Quaternion _targetRotation;

    void Start()
    {
        // Tính toán góc xoay mục tiêu khi mở
        _targetRotation = Quaternion.Euler(0, openAngle, 0) * transform.rotation;
    }

    void Update()
    {
        if (_isOpening)
        {
            // Xoay từ từ cánh cửa tới góc đích
            transform.rotation = Quaternion.Lerp(transform.rotation, _targetRotation, Time.deltaTime * openSpeed);
        }
    }

    // Hàm này sẽ được Signal Receiver trên Timeline gọi tới
    public void OpenGate()
    {
        _isOpening = true;
        Debug.Log("Timeline gửi tín hiệu -> Cổng đang mở!");
    }
}
