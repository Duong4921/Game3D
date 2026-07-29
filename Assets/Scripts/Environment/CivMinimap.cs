using UnityEngine;
using UnityEngine.UI;

namespace MiniCiv
{
    public class CivMinimap : MonoBehaviour
    {
        [Header("Tùy chỉnh Camera")]
        [Tooltip("Có muốn Minimap chạy theo Camera chính không?")]
        public bool followMainCamera = true;

        [Tooltip("Độ cao của Camera Vệ tinh so với mặt đất (Với Orthographic, nó không làm đổi độ zoom)")]
        public float cameraHeight = 150f;
        
        [Tooltip("Chỉnh số này ĐỂ ZOOM BẢN ĐỒ. Số càng nhỏ càng Zoom vào gần!")]
        public float cameraZoom = 30f;

        [Tooltip("Tầm nhìn tối đa của Camera (Tăng lên nếu bản đồ bị cắt xén)")]
        public float farClipPlane = 1000f;

        private Camera minimapCamera;
        private RenderTexture renderTexture;
        private RawImage rawImage;
        private bool isSetup = false;

        void Start()
        {
            Debug.Log("<color=cyan>[Minimap]</color> Script CivMinimap đã được khởi động trên " + gameObject.name);
        }

        void Update()
        {
            if (!isSetup)
            {
                if (CivGameManager.Instance == null) return;
                if (CivGameManager.Instance.mapEntity == null) return;

                Debug.Log("<color=cyan>[Minimap]</color> GameManager và MapEntity đã sẵn sàng, tiến hành Setup Minimap!");
                SetupMinimap();
                isSetup = true;
            }

            // Cho phép chỉnh sửa Real-time trong Editor
            if (isSetup && minimapCamera != null)
            {
                minimapCamera.orthographicSize = cameraZoom;
                minimapCamera.farClipPlane = farClipPlane;
                
                Vector3 pos = minimapCamera.transform.position;
                pos.y = cameraHeight;

                if (followMainCamera && Camera.main != null)
                {
                    // Chạy theo góc nhìn của người chơi
                    pos.x = Camera.main.transform.position.x;
                    pos.z = Camera.main.transform.position.z;
                }

                minimapCamera.transform.position = pos;
            }
        }

        void SetupMinimap()
        {
            // Tạo một GameObject con để chứa RawImage (tránh xung đột với Image của cái khung)
            GameObject rawImgObj = new GameObject("MinimapRawImage");
            rawImgObj.transform.SetParent(transform, false);
            
            RectTransform rt = rawImgObj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            rawImage = rawImgObj.AddComponent<RawImage>();

            GameObject camObj = new GameObject("MinimapCamera");
            minimapCamera = camObj.AddComponent<Camera>();
            minimapCamera.orthographic = true;
            
            // Lấy bán kính bản đồ để scale Camera cho vừa vặn
            minimapCamera.orthographicSize = cameraZoom; 
            minimapCamera.farClipPlane = farClipPlane;

            minimapCamera.clearFlags = CameraClearFlags.SolidColor;
            minimapCamera.backgroundColor = new Color(0.2f, 0.6f, 0.8f); // Màu biển
            minimapCamera.cullingMask = ~LayerMask.GetMask("UI"); // Không render UI vào Minimap
            
            minimapCamera.transform.rotation = Quaternion.Euler(90, 0, 0);

            // Đặt camera ở trung tâm map hoặc theo main camera
            Vector3 center = CivGameManager.Instance.mapEntity.WorldPosition(Vector3Int.zero);
            if (followMainCamera && Camera.main != null)
            {
                center = Camera.main.transform.position;
            }
            minimapCamera.transform.position = new Vector3(center.x, cameraHeight, center.z);

            // Tạo RenderTexture 512x512 cho nét
            renderTexture = new RenderTexture(512, 512, 16);
            renderTexture.name = "MinimapRT";
            
            minimapCamera.targetTexture = renderTexture;
            rawImage.texture = renderTexture;
            Debug.Log($"<color=cyan>[Minimap]</color> Đã tạo Camera tại {minimapCamera.transform.position} và cấp phát RenderTexture 512x512 thành công!");
        }
        
        void OnDestroy()
        {
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }
        }
    }
}
