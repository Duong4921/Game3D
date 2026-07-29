// Gắn script này vào: Một GameObject trống đóng vai trò quản lý Camera (CameraManager)
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class De1_Cau2_CameraFollow : MonoBehaviour
{
    [Header("Cinemachine Settings")]
    public CinemachineCamera vcam;
    public Transform player;

    private Coroutine focusCoroutine;

    void Start()
    {
        // Mặc định bám theo Player
        if (vcam != null && player != null)
        {
            vcam.Follow = player;
            vcam.LookAt = player;
        }
    }

    public void TemporarilyFocus(Transform newTarget, float duration)
    {
        if (vcam == null) return;

        if (focusCoroutine != null)
        {
            StopCoroutine(focusCoroutine);
        }
        focusCoroutine = StartCoroutine(FocusRoutine(newTarget, duration));
    }

    private IEnumerator FocusRoutine(Transform tempTarget, float duration)
    {
        // Chuyển góc nhìn sang Enemy
        vcam.Follow = tempTarget;
        vcam.LookAt = tempTarget;

        yield return new WaitForSeconds(duration);

        // Quay lại nhìn Player
        vcam.Follow = player;
        vcam.LookAt = player;
    }
}
