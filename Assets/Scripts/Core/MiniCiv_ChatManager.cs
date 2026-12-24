using UnityEngine;
using Fusion;

namespace MiniCiv
{
    public class MiniCiv_ChatManager : NetworkBehaviour
    {
        public static MiniCiv_ChatManager Instance;

        public event System.Action<string> OnMessageReceived;

        public override void Spawned()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SendMessageGlobal(string message)
        {
            if (Runner != null)
            {
                Rpc_SendMessage(Runner.LocalPlayer.PlayerId, message);
            }
        }

        [Rpc(RpcSources.All, RpcTargets.All)]
        public void Rpc_SendMessage(int senderId, string message)
        {
            string formattedMessage = $"[Tướng {senderId}]: {message}";
            Debug.Log($"<color=white>[Chat]</color> {formattedMessage}");
            OnMessageReceived?.Invoke(formattedMessage);
        }
    }
}
