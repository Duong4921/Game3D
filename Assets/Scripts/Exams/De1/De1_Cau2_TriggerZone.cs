// Gắn script này vào: Một GameObject đóng vai trò làm vùng kích hoạt (Ví dụ: Cube vô hình có Collider đánh dấu 'Is Trigger')
using UnityEngine;

public class De1_Cau2_TriggerZone : MonoBehaviour
{
    public De1_Cau2_CameraFollow cameraScript;
    public Transform enemyTarget;
    public float focusDuration = 3f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (cameraScript != null && enemyTarget != null)
            {
                cameraScript.TemporarilyFocus(enemyTarget, focusDuration);
            }
        }
    }
}
