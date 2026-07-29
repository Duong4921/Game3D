using UnityEngine;

public class Lab2_Ex2_FrameRateController : MonoBehaviour
{
    // Bật FPS cap trên các thiết bị không giới hạn hoặc set 60 cho mượt
    public int targetFPS = 60;

    void Start()
    {
        // Tắt VSync để targetFrameRate có hiệu lực
        QualitySettings.vSyncCount = 0;
        
        // Đặt mức khung hình tối đa
        Application.targetFrameRate = targetFPS;
    }
}
