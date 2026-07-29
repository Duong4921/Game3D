using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraController : MonoBehaviour
{
    [Header("--- DI CHUYỂN ---")]
    public float normalSpeed = 20f;
    public float climbSpeed = 15f;

    [Header("--- XOAY GÓC NHÌN (Cảm ứng) ---")]
    public float touchSensitivity = 0.2f;
    public float mouseSensitivity = 3f;
    
    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        Vector3 rot = transform.localRotation.eulerAngles;
        rotationY = rot.y;
        rotationX = rot.x;
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (MobileJoystick.Instance != null && (MobileJoystick.Instance.Horizontal() != 0 || MobileJoystick.Instance.Vertical() != 0))
        {
            moveX = MobileJoystick.Instance.Horizontal();
            moveZ = MobileJoystick.Instance.Vertical();
        }
        else
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveZ += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveZ -= 1f;
            }
#else
            moveX = Input.GetAxis("Horizontal");
            moveZ = Input.GetAxis("Vertical");
#endif
        }

        float moveY = 0f;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.eKey.isPressed) moveY = 1f;
            if (Keyboard.current.qKey.isPressed) moveY = -1f;
        }
#else
        if (Input.GetKey(KeyCode.E)) moveY = 1f;
        if (Input.GetKey(KeyCode.Q)) moveY = -1f;
#endif

        Vector3 moveDirection = (transform.right * moveX) + (transform.forward * moveZ) + (Vector3.up * moveY);
        transform.position += moveDirection * normalSpeed * Time.deltaTime;
    }

    private void HandleRotation()
    {
#if ENABLE_INPUT_SYSTEM
        // 1. Màn hình cảm ứng (Input System Mới)
        if (Touchscreen.current != null && Touchscreen.current.touches.Count > 0)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.isInProgress)
                {
                    Vector2 pos = touch.position.ReadValue();
                    if (pos.x < Screen.width / 2f) continue;

                    Vector2 delta = touch.delta.ReadValue();
                    rotationY += delta.x * touchSensitivity * 0.5f;
                    rotationX -= delta.y * touchSensitivity * 0.5f;

                    rotationX = Mathf.Clamp(rotationX, -90f, 90f);
                    transform.localRotation = Euler(rotationX, rotationY);
                    return;
                }
            }
        }

        // 2. Chuột phải (Input System Mới)
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            rotationY += delta.x * mouseSensitivity * 0.05f;
            rotationX -= delta.y * mouseSensitivity * 0.05f;

            rotationX = Mathf.Clamp(rotationX, -90f, 90f);
            transform.localRotation = Euler(rotationX, rotationY);
        }
#else
        // 1. Màn hình cảm ứng (Input Cũ)
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.position.x < Screen.width / 2f) continue;

                if (touch.phase == TouchPhase.Moved)
                {
                    rotationY += touch.deltaPosition.x * touchSensitivity;
                    rotationX -= touch.deltaPosition.y * touchSensitivity;

                    rotationX = Mathf.Clamp(rotationX, -90f, 90f);
                    transform.localRotation = Euler(rotationX, rotationY);
                    return; 
                }
            }
        }

        // 2. Chuột phải (Input Cũ)
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            rotationY += mouseX;
            rotationX -= mouseY;

            rotationX = Mathf.Clamp(rotationX, -90f, 90f);
            transform.localRotation = Euler(rotationX, rotationY);
        }
#endif
    }
    
    private Quaternion Euler(float x, float y)
    {
        return Quaternion.Euler(x, y, 0f);
    }
}
