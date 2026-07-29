using UnityEngine;

namespace MiniCiv
{
    public class CivCameraController : MonoBehaviour
    {
        public float panSpeed = 15f;
        public float scrollSpeed = 80f;
        
        [Header("Giới hạn Zoom")]
        public float minY = 5f;
        public float maxY = 25f;

        [Header("Giới hạn Lướt Camera")]
        public float minX = -30f;
        public float maxX = 30f;
        public float minZ = -40f;
        public float maxZ = 20f;

        private Camera _cam;

        void Start()
        {
            _cam = GetComponent<Camera>();
        }

        void Update()
        {
            Vector3 pos = transform.position;
            
            float moveX = 0f;
            float moveZ = 0f;
            float scroll = 0f;
            Vector2 mousePos = Vector2.zero;

            if (Input.GetKey("w") || Input.GetKey(KeyCode.UpArrow)) moveZ += 1f;
            if (Input.GetKey("s") || Input.GetKey(KeyCode.DownArrow)) moveZ -= 1f;
            if (Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow)) moveX += 1f;
            if (Input.GetKey("a") || Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;
            mousePos = Input.mousePosition;
            scroll = Input.GetAxis("Mouse ScrollWheel");

            // Lướt chuột ra mép màn hình (Chỉ lướt khi cửa sổ Game đang được Focus/Click vào)
            if (Application.isFocused)
            {
                if (mousePos.x > 0 && mousePos.x < Screen.width && mousePos.y > 0 && mousePos.y < Screen.height)
                {
                    if (mousePos.y >= Screen.height - 10) moveZ += 1f;
                    if (mousePos.y <= 10) moveZ -= 1f;
                    if (mousePos.x >= Screen.width - 10) moveX += 1f;
                    if (mousePos.x <= 10) moveX -= 1f;
                }
            }

            pos.z += moveZ * panSpeed * Time.deltaTime;
            pos.x += moveX * panSpeed * Time.deltaTime;

            // Xử lý Zoom
            if (_cam != null && _cam.orthographic)
            {
                // Zoom cho Camera 2D (Chỉnh Ortho Size)
                _cam.orthographicSize -= scroll * scrollSpeed * 0.5f;
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize, minY, maxY);
            }
            else
            {
                // Zoom cho Camera 3D (Đưa Camera lên cao/xuống thấp)
                pos.y -= scroll * scrollSpeed * 2f;
                pos.y = Mathf.Clamp(pos.y, minY, maxY);

                // Bù trừ tiến lùi khi zoom 3D để giữ nguyên mục tiêu
                if (scroll != 0) pos.z += scroll * scrollSpeed * 1f;
            }

            // Wrap trục X để tạo cảm giác Trái Đất hình trụ
            CivMapGenerator mapGen = FindFirstObjectByType<CivMapGenerator>();
            if (mapGen != null)
            {
                float w = mapGen.worldWidthOffset;
                if (pos.x > w / 2f) pos.x -= w;
                else if (pos.x < -w / 2f) pos.x += w;
            }

            pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

            transform.position = pos;
        }

        public void FocusOn(Vector3 target)
        {
            transform.position = new Vector3(target.x, transform.position.y, target.z - 8f);
        }
    }
}
