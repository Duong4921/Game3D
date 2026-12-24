using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace MiniCiv
{
    public class CivLeaderboardUI : MonoBehaviour
    {
        private GameObject panelObj;
        private TextMeshProUGUI listText;
        private bool isVisible = false;

        void Start()
        {
            // Build the UI dynamically
            BuildUI();

            // Subscribe to PlayFab events
            if (MiniCiv_PlayFabManager.Instance != null)
            {
                MiniCiv_PlayFabManager.Instance.OnLeaderboardReceived += UpdateLeaderboardUI;
            }
        }

        void OnDestroy()
        {
            if (MiniCiv_PlayFabManager.Instance != null)
            {
                MiniCiv_PlayFabManager.Instance.OnLeaderboardReceived -= UpdateLeaderboardUI;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ToggleLeaderboard();
            }
        }

        public void ToggleLeaderboard()
        {
            isVisible = !isVisible;
            panelObj.SetActive(isVisible);

            if (isVisible)
            {
                listText.text = "Đang tải dữ liệu...";
                if (MiniCiv_PlayFabManager.Instance != null)
                {
                    MiniCiv_PlayFabManager.Instance.GetLeaderboard();
                }
            }
        }

        private void UpdateLeaderboardUI(List<PlayFab.ClientModels.PlayerLeaderboardEntry> leaderboard)
        {
            if (leaderboard == null || leaderboard.Count == 0)
            {
                listText.text = "Bảng xếp hạng trống!";
                return;
            }

            string content = "";
            foreach (var entry in leaderboard)
            {
                string name = string.IsNullOrEmpty(entry.DisplayName) ? $"ID: {entry.PlayFabId}" : entry.DisplayName;
                content += $"#{entry.Position + 1} - {name} - {entry.StatValue} Sát Thương\n";
            }
            listText.text = content;
        }

        private void BuildUI()
        {
            // Create Canvas if not exists on this object, or just attach to current Canvas
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            Transform root = parentCanvas != null ? parentCanvas.transform : transform;

            // Panel Background
            panelObj = new GameObject("LeaderboardPanel");
            panelObj.transform.SetParent(root, false);
            var panelRect = panelObj.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(500, 500); // Rộng hơn chút để chứa chữ Sát Thương
            panelRect.anchoredPosition = Vector2.zero;

            var panelImg = panelObj.AddComponent<Image>();
            panelImg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            // Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(panelObj.transform, false);
            var titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.sizeDelta = new Vector2(0, 50);
            titleRect.anchoredPosition = new Vector2(0, -25);

            var titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "BẢNG XẾP HẠNG (SÁT THƯƠNG)";
            titleText.fontSize = 24;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.yellow;
            titleText.fontStyle = FontStyles.Bold;

            // List Content
            GameObject listObj = new GameObject("ListContent");
            listObj.transform.SetParent(panelObj.transform, false);
            var listRect = listObj.AddComponent<RectTransform>();
            listRect.anchorMin = new Vector2(0, 0);
            listRect.anchorMax = new Vector2(1, 1);
            listRect.offsetMin = new Vector2(20, 20); // bottom left padding
            listRect.offsetMax = new Vector2(-20, -60); // top right padding

            listText = listObj.AddComponent<TextMeshProUGUI>();
            listText.text = "Bấm TAB để tải dữ liệu...";
            listText.fontSize = 20;
            listText.alignment = TextAlignmentOptions.TopLeft;
            listText.color = Color.white;

            // Close Hint
            GameObject hintObj = new GameObject("Hint");
            hintObj.transform.SetParent(panelObj.transform, false);
            var hintRect = hintObj.AddComponent<RectTransform>();
            hintRect.anchorMin = new Vector2(0, 0);
            hintRect.anchorMax = new Vector2(1, 0);
            hintRect.sizeDelta = new Vector2(0, 30);
            hintRect.anchoredPosition = new Vector2(0, 15);

            var hintText = hintObj.AddComponent<TextMeshProUGUI>();
            hintText.text = "(Bấm TAB để đóng)";
            hintText.fontSize = 14;
            hintText.alignment = TextAlignmentOptions.Center;
            hintText.color = Color.gray;

            panelObj.SetActive(false);
        }
    }
}
