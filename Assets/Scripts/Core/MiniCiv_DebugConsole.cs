using UnityEngine;
using System.Collections.Generic;

namespace MiniCiv.Utils
{
    public class MiniCiv_DebugConsole : MonoBehaviour
    {
        private struct LogMessage
        {
            public string message;
            public LogType type;
        }

        private List<LogMessage> logs = new List<LogMessage>();
        private Vector2 scrollPosition;
        private bool showConsole = false;
        private const int maxLogs = 150;

        // Tự động sinh ra khi chạy Game/Build, người dùng không cần kéo thả tay!
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void AutoSpawn()
        {
            var go = new GameObject("MiniCiv_DebugConsole");
            go.AddComponent<MiniCiv_DebugConsole>();
            DontDestroyOnLoad(go);
        }

        private void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }

        private void HandleLog(string logString, string stackTrace, LogType type)
        {
            logs.Add(new LogMessage() { message = logString, type = type });
            if (logs.Count > maxLogs) logs.RemoveAt(0);
            scrollPosition.y = Mathf.Infinity; // Tự động cuộn xuống dòng mới nhất
        }

        private void Update()
        {
            // Bấm phím ~ (dưới nút Esc) hoặc F1 để bật tắt
            if (Input.GetKeyDown(KeyCode.BackQuote) || Input.GetKeyDown(KeyCode.F1))
            {
                showConsole = !showConsole;
            }
        }

        private void OnGUI()
        {
            if (!showConsole) return;

            GUI.depth = -1000; // Ưu tiên vẽ đè lên tất cả UI khác
            
            // Vẽ bảng nền đen mờ mờ ở nửa trên màn hình
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, new Color(0, 0, 0, 0.8f));
            tex.Apply();
            GUI.DrawTexture(new Rect(10, 10, Screen.width - 20, Screen.height * 0.6f), tex);
            
            GUI.Label(new Rect(20, 15, 300, 20), "<color=cyan><b>MINICIV IN-GAME CONSOLE</b></color> (Bấm ` hoặc F1 để đóng)");
            
            GUILayout.BeginArea(new Rect(20, 40, Screen.width - 40, Screen.height * 0.6f - 50));
            scrollPosition = GUILayout.BeginScrollView(scrollPosition);
            
            foreach (var log in logs)
            {
                GUIStyle style = new GUIStyle(GUI.skin.label);
                style.richText = true; // Hỗ trợ màu HTML Color tags
                style.wordWrap = true;
                
                string prefix = "";
                if (log.type == LogType.Error || log.type == LogType.Exception) 
                {
                    style.normal.textColor = Color.red;
                    prefix = "[LỖI] ";
                }
                else if (log.type == LogType.Warning) 
                {
                    style.normal.textColor = Color.yellow;
                    prefix = "[CẢNH BÁO] ";
                }
                else 
                {
                    style.normal.textColor = Color.white;
                }
                
                GUILayout.Label(prefix + log.message, style);
            }
            
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
