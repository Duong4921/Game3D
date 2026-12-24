using UnityEngine;
using Photon.Chat;
using ExitGames.Client.Photon;

namespace MiniCiv
{
    public class MiniCiv_PhotonChatManager : MonoBehaviour, IChatClientListener
    {
        public static MiniCiv_PhotonChatManager Instance;
        private ChatClient chatClient;
        
        public event System.Action<string> OnMessageReceived;
        
        [Header("Config")]
        public string chatAppId = "5ff10b00-cdc8-4460-a38b-3ab189e8ad8c";
        public string currentChannel = "GlobalRegion";
        
        private string userName;
        private bool isConnected;

        private void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
        }

        private void Start()
        {
            // Tự tạo một ID ngẫu nhiên cho user nếu chưa đăng nhập hệ thống nào khác
            userName = "Player_" + Random.Range(1000, 9999);
            
            // Đọc AppID từ Inspector (Bạn phải điền bằng tay trong Unity Editor)
            if (string.IsNullOrEmpty(chatAppId))
            {
                Debug.LogWarning("Chưa nhập Chat App ID!");
            }
            Connect();
        }

        private void Update()
        {
            if (chatClient != null)
            {
                chatClient.Service(); // Hàm này cần gọi liên tục để duy trì kết nối
            }
        }

        public void Connect()
        {
            if (string.IsNullOrEmpty(chatAppId))
            {
                Debug.LogWarning("<color=orange>[Photon Chat]</color> Chưa điền Chat App ID! Hãy cấu hình trong PhotonServerSettings hoặc Inspector.");
                return;
            }

            if (chatClient == null)
            {
                chatClient = new ChatClient(this, ExitGames.Client.Photon.ConnectionProtocol.Tcp);
                chatClient.ChatRegion = "asia";
            }
            else
            {
                chatClient.Disconnect(); // Ngắt kết nối cũ trước khi thử lại
            }
            
            chatClient.DebugOut = DebugLevel.ALL;
            chatClient.Connect(chatAppId, "1.0", new AuthenticationValues(userName));
            Debug.Log($"<color=cyan>[Photon Chat]</color> Đang kết nối tới server với tên: {userName}...");
        }

        public void SendMessageGlobal(string message)
        {
            if (isConnected)
            {
                chatClient.PublishMessage(currentChannel, message);
            }
            else
            {
                Debug.LogWarning("<color=orange>[Photon Chat]</color> Chưa kết nối, không thể gửi tin!");
            }
        }

        // --- IChatClientListener INTERFACES ---
        
        public void DebugReturn(DebugLevel level, string message) 
        { 
            Debug.Log($"<color=gray>[Photon Chat Lõi]</color> {level}: {message}");
        }

        public void OnDisconnected()
        {
            isConnected = false;
            string cause = chatClient != null ? chatClient.State.ToString() : "Unknown";
            Debug.LogWarning($"<color=yellow>[Photon Chat]</color> Đã ngắt kết nối. Trạng thái hiện tại: {cause}. Đang thử kết nối lại sau 3 giây...");
            Invoke(nameof(Connect), 3f);
        }

        public void OnConnected()
        {
            isConnected = true;
            Debug.Log("<color=green>[Photon Chat]</color> Đã kết nối thành công! Đang vào kênh...");
            chatClient.Subscribe(new string[] { currentChannel });
        }

        public void OnChatStateChange(ChatState state) { }

        public void OnGetMessages(string channelName, string[] senders, object[] messages)
        {
            for (int i = 0; i < senders.Length; i++)
            {
                string formattedMsg = $"<color=yellow>[Thế giới]</color> <b>{senders[i]}</b>: {messages[i]}";
                Debug.Log(formattedMsg);
                OnMessageReceived?.Invoke(formattedMsg);
            }
        }

        public void OnPrivateMessage(string sender, object message, string channelName) { }
        public void OnSubscribed(string[] channels, bool[] results)
        {
            Debug.Log($"<color=green>[Photon Chat]</color> Đã vào kênh: {channels[0]}");
        }
        public void OnUnsubscribed(string[] channels) { }
        public void OnStatusUpdate(string user, int status, bool gotMessage, object message) { }
        public void OnUserSubscribed(string channel, string user) { }
        public void OnUserUnsubscribed(string channel, string user) { }

        private void OnApplicationQuit()
        {
            if (chatClient != null) chatClient.Disconnect();
        }
    }
}
