using UnityEngine;

public class Lab2FramerateController : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Số khung hình tối đa trên giây (Ví dụ: 60)")]
    public int targetFPS = 60;

    void Awake()
    {
        // Vô hiệu hóa VSync (đồng bộ dọc) thì tính năng ép xung FPS mới hoạt động
        QualitySettings.vSyncCount = 0;
        
        // Cố định framerate
        Application.targetFrameRate = targetFPS;
        
        Debug.Log($"<color=yellow>[Lab 2]</color> Đã khóa Framerate ở mức: {targetFPS} FPS");
    }
}
