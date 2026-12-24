using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MiniCiv
{
    public class MiniCiv_ChatUI : MonoBehaviour
    {
        public TMP_InputField chatInput;
        public UnityEngine.UI.InputField legacyChatInput;
        
        public Button sendButton;
        
        public TextMeshProUGUI chatHistoryText;
        public UnityEngine.UI.Text legacyChatHistoryText;
        
        [Header("Chế độ Chat (Lab 7 - Bài 3)")]
        public Toggle chatModeToggle; // Đánh dấu = Photon Chat, Không đánh dấu = Fusion Chat (Local)
        public bool usePhotonChat = true;

        void Start()
        {
            if (sendButton != null) sendButton.onClick.AddListener(OnSendClicked);
            if (chatInput != null) chatInput.onSubmit.AddListener(delegate { OnSendClicked(); });
            if (legacyChatInput != null) legacyChatInput.onSubmit.AddListener(delegate { OnSendClicked(); });
            
            if (chatModeToggle != null)
            {
                chatModeToggle.isOn = usePhotonChat;
                chatModeToggle.onValueChanged.AddListener(isOn => usePhotonChat = isOn);
            }

            // Đợi ChatManager spawn ra xong mới gán event
            Invoke(nameof(BindChatManager), 1f);
        }

        void BindChatManager()
        {
            bool bound = false;

            // Lắng nghe Fusion Chat (Kênh nội bộ)
            if (MiniCiv_ChatManager.Instance != null)
            {
                MiniCiv_ChatManager.Instance.OnMessageReceived += HandleNewMessage;
                bound = true;
            }

            // Lắng nghe Photon Chat (Kênh Thế giới)
            if (MiniCiv_PhotonChatManager.Instance != null)
            {
                MiniCiv_PhotonChatManager.Instance.OnMessageReceived += HandleNewMessage;
                bound = true;
            }

            if (!bound)
            {
                // Thử lại nếu mạng hơi lag
                Invoke(nameof(BindChatManager), 1f);
            }
        }

        void OnSendClicked()
        {
            string txt = chatInput != null ? chatInput.text : (legacyChatInput != null ? legacyChatInput.text : "");
            if (string.IsNullOrWhiteSpace(txt)) return;
            
            if (usePhotonChat && MiniCiv_PhotonChatManager.Instance != null)
            {
                MiniCiv_PhotonChatManager.Instance.SendMessageGlobal(txt);
            }
            else if (MiniCiv_ChatManager.Instance != null)
            {
                MiniCiv_ChatManager.Instance.SendMessageGlobal(txt);
            }
            
            if (chatInput != null) { chatInput.text = ""; chatInput.ActivateInputField(); }
            if (legacyChatInput != null) { legacyChatInput.text = ""; legacyChatInput.ActivateInputField(); }
        }

        void HandleNewMessage(string msg)
        {
            if (chatHistoryText != null) chatHistoryText.text += "\n" + msg;
            if (legacyChatHistoryText != null) legacyChatHistoryText.text += "\n" + msg;
        }
        
        private void OnDestroy()
        {
            if (MiniCiv_ChatManager.Instance != null)
            {
                MiniCiv_ChatManager.Instance.OnMessageReceived -= HandleNewMessage;
            }
            if (MiniCiv_PhotonChatManager.Instance != null)
            {
                MiniCiv_PhotonChatManager.Instance.OnMessageReceived -= HandleNewMessage;
            }
        }
    }
}
