using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;

namespace MiniCiv
{
    public class MiniCiv_PlayFabManager : MonoBehaviour
    {
        public static MiniCiv_PlayFabManager Instance;
        private string playFabId;

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
        }

        void Start()
        {
            // Thiết lập Title ID do người dùng cung cấp
            PlayFabSettings.staticSettings.TitleId = "1C97C2";
            Login();
        }

        void Login()
        {
            string customId = SystemInfo.deviceUniqueIdentifier;
#if UNITY_EDITOR
            // Trong lúc test trên Editor, tự động thêm một dãy số ngẫu nhiên vào đuôi ID 
            // để giả lập 2 máy tính khác nhau (nếu chạy 1 bản Editor, 1 bản Build trên cùng 1 máy).
            customId += "_" + Random.Range(1000, 9999).ToString();
#endif
            var request = new LoginWithCustomIDRequest
            {
                CustomId = customId,
                CreateAccount = true
            };
            PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
        }

        public int totalDamageDealt = 0;
        public event System.Action<List<PlayFab.ClientModels.PlayerLeaderboardEntry>> OnLeaderboardReceived;
        public string playerName;

        void OnLoginSuccess(LoginResult result)
        {
            Debug.Log("<color=green>[PlayFab]</color> Đăng nhập thành công! ID: " + result.PlayFabId);
            playFabId = result.PlayFabId;
            
            // Đặt tên ngẫu nhiên nếu chưa có
            playerName = "Player_" + Random.Range(1000, 9999);
            var request = new UpdateUserTitleDisplayNameRequest { DisplayName = playerName };
            PlayFabClientAPI.UpdateUserTitleDisplayName(request, 
                res => Debug.Log($"<color=cyan>[PlayFab]</color> Cập nhật DisplayName thành công: {res.DisplayName}"),
                err => Debug.LogWarning($"<color=orange>[PlayFab]</color> Lỗi đặt tên: {err.ErrorMessage}"));
        }

        void OnLoginFailure(PlayFabError error)
        {
            Debug.LogError("<color=red>[PlayFab Lỗi]</color> " + error.GenerateErrorReport());
        }

        public void AddAndSaveDamage(int damage)
        {
            totalDamageDealt += damage;
            SaveDamageCount(totalDamageDealt);
        }

        public void SaveDamageCount(int damage)
        {
            if (string.IsNullOrEmpty(playFabId)) return;

            var request = new UpdatePlayerStatisticsRequest
            {
                Statistics = new List<StatisticUpdate>
                {
                    new StatisticUpdate { StatisticName = "TotalDamage", Value = damage }
                }
            };
            
            PlayFabClientAPI.UpdatePlayerStatistics(request, 
                result => Debug.Log($"<color=cyan>[PlayFab]</color> Đã lưu Tổng Sát Thương ({damage}) lên Leaderboard thành công!"),
                error => Debug.LogError("<color=red>[PlayFab Lỗi]</color> Lỗi lưu điểm: " + error.GenerateErrorReport())
            );
        }

        public void GetLeaderboard()
        {
            var request = new GetLeaderboardRequest
            {
                StatisticName = "TotalDamage",
                StartPosition = 0,
                MaxResultsCount = 10
            };
            PlayFabClientAPI.GetLeaderboard(request, 
                result => {
                    Debug.Log($"<color=green>[PlayFab Leaderboard]</color> Đã tải {result.Leaderboard.Count} người chơi!");
                    OnLeaderboardReceived?.Invoke(result.Leaderboard);
                },
                error => Debug.LogError("<color=red>[PlayFab Lỗi]</color> Lỗi tải Leaderboard: " + error.GenerateErrorReport())
            );
        }
    }
}
