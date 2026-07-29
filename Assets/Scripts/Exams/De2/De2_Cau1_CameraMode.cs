// Gắn script này vào: Main Camera (Nếu dùng di chuyển thường) hoặc CameraManager
using UnityEngine;

public class De2_Cau1_CameraMode : MonoBehaviour
{
    public Transform target;
    
    [Header("Third Person Mode")]
    public Vector3 tpsOffset = new Vector3(0, 5, -5);
    public Vector3 tpsRotation = new Vector3(30, 0, 0);

    [Header("Top Down Mode")]
    public Vector3 topDownOffset = new Vector3(0, 15, 0);
    public Vector3 topDownRotation = new Vector3(90, 0, 0);

    public float transitionSpeed = 5f;

    private bool isTopDown = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            isTopDown = !isTopDown;
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 targetOffset = isTopDown ? topDownOffset : tpsOffset;
            Vector3 targetEuler = isTopDown ? topDownRotation : tpsRotation;

            Vector3 desiredPosition = target.position + targetOffset;
            Quaternion desiredRotation = Quaternion.Euler(targetEuler);

            // Di chuyển mượt mà
            transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * transitionSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * transitionSpeed);
        }
    }
}
