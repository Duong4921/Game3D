#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using MiniCiv;

namespace MiniCiv.EditorTools
{
    public class ChatUISetupTool : EditorWindow
    {
        [MenuItem("MiniCiv/3. Tự động tạo Giao diện Chat (Lab 7)")]
        public static void CreateChatUI()
        {
            // 1. Tìm Canvas hiện có
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Chưa có Canvas nào trong Scene! Vui lòng tạo Canvas trước.");
                return;
            }

            // Xoá cái cũ nếu đã từng tạo để tránh trùng lặp
            Transform oldChat = canvas.transform.Find("Chat_Panel");
            if (oldChat != null) DestroyImmediate(oldChat.gameObject);

            // 2. Tạo Chat Panel (Khu vực chứa chat)
            GameObject chatPanelObj = new GameObject("Chat_Panel");
            chatPanelObj.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = chatPanelObj.AddComponent<RectTransform>();
            Image panelImg = chatPanelObj.AddComponent<Image>();
            panelImg.color = new Color(0, 0, 0, 0.7f); 
            
            panelRect.anchorMin = new Vector2(0, 0);
            panelRect.anchorMax = new Vector2(0, 0);
            panelRect.pivot = new Vector2(0, 0);
            panelRect.anchoredPosition = new Vector2(250, 200); 
            panelRect.sizeDelta = new Vector2(400, 300);

            // 3. Tạo Khu vực Lịch sử tin nhắn (Chat History) bằng Legacy UI
            GameObject historyObj = new GameObject("Chat_History");
            historyObj.transform.SetParent(chatPanelObj.transform, false);
            RectTransform historyRect = historyObj.AddComponent<RectTransform>();
            historyRect.anchorMin = new Vector2(0, 0.2f);
            historyRect.anchorMax = new Vector2(1, 1);
            historyRect.offsetMin = new Vector2(10, 10);
            historyRect.offsetMax = new Vector2(-10, -10);
            
            Text historyText = historyObj.AddComponent<Text>();
            historyText.text = "Chào mừng đến với Kênh Thế Giới!\n";
            historyText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            historyText.fontSize = 16;
            historyText.color = Color.white;
            historyText.alignment = TextAnchor.LowerLeft;

            // 4. Tạo Input Field (Legacy)
            GameObject inputObj = DefaultControls.CreateInputField(new DefaultControls.Resources { standard = null });
            inputObj.name = "Chat_Input";
            inputObj.transform.SetParent(chatPanelObj.transform, false);
            RectTransform inputRect = inputObj.GetComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0, 0);
            inputRect.anchorMax = new Vector2(0.7f, 0.2f);
            inputRect.offsetMin = new Vector2(10, 10);
            inputRect.offsetMax = new Vector2(-10, -10);
            InputField inputField = inputObj.GetComponent<InputField>();

            // 5. Tạo Nút Gửi (Send Button)
            GameObject btnObj = DefaultControls.CreateButton(new DefaultControls.Resources { standard = null });
            btnObj.name = "Chat_SendBtn";
            btnObj.transform.SetParent(chatPanelObj.transform, false);
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.7f, 0);
            btnRect.anchorMax = new Vector2(1, 0.2f);
            btnRect.offsetMin = new Vector2(10, 10);
            btnRect.offsetMax = new Vector2(-10, -10);
            Button sendBtn = btnObj.GetComponent<Button>();
            btnObj.GetComponentInChildren<Text>().text = "Gửi";

            // 6. Tạo Nút Gạt Toggle (Chọn kênh Chat Local / Global)
            GameObject toggleObj = DefaultControls.CreateToggle(new DefaultControls.Resources { standard = null, checkmark = null });
            toggleObj.name = "Chat_ModeToggle";
            toggleObj.transform.SetParent(chatPanelObj.transform, false);
            RectTransform toggleRect = toggleObj.GetComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0, 1);
            toggleRect.anchorMax = new Vector2(1, 1);
            toggleRect.offsetMin = new Vector2(10, 10);
            toggleRect.offsetMax = new Vector2(-10, 40);
            Toggle modeToggle = toggleObj.GetComponent<Toggle>();
            modeToggle.isOn = true;
            Text toggleText = toggleObj.GetComponentInChildren<Text>();
            toggleText.text = "Kênh Thế Giới (Photon)";
            toggleText.color = Color.white;

            // Đổi màu nền InputField
            inputObj.GetComponent<Image>().color = new Color(0.9f, 0.9f, 0.9f);
            btnObj.GetComponent<Image>().color = new Color(0.9f, 0.9f, 0.9f);

            // 7. Gắn Script MiniCiv_ChatUI vào Panel và nối dây
            MiniCiv_ChatUI chatUI = chatPanelObj.AddComponent<MiniCiv_ChatUI>();
            chatUI.legacyChatInput = inputField; // <--- Sử dụng biến Legacy
            chatUI.sendButton = sendBtn;
            chatUI.legacyChatHistoryText = historyText; // <--- Sử dụng biến Legacy
            chatUI.chatModeToggle = modeToggle;
            chatUI.usePhotonChat = true;

            // 8. Đảm bảo GameManager có gắn Chat Manager
            MiniCiv_ChatManager chatManager = Object.FindFirstObjectByType<MiniCiv_ChatManager>();
            if (chatManager == null)
            {
                GameObject managerObj = GameObject.Find("MiniCiv_GameManager") ?? new GameObject("MiniCiv_GameManager");
                chatManager = managerObj.AddComponent<MiniCiv_ChatManager>();
            }
            
            MiniCiv_PhotonChatManager photonManager = Object.FindFirstObjectByType<MiniCiv_PhotonChatManager>();
            if (photonManager == null)
            {
                GameObject managerObj = GameObject.Find("MiniCiv_GameManager") ?? new GameObject("MiniCiv_GameManager");
                photonManager = managerObj.AddComponent<MiniCiv_PhotonChatManager>();
            }

            Selection.activeGameObject = chatPanelObj;
            Debug.Log("<color=green>[Thành công]</color> Đã tạo xong Giao diện Chat tự động (Legacy)!");
        }
    }
}
#endif
