using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MiniCiv
{
    public enum UIState
    {
        Default,
        SelectUnit,
        SelectCity
    }

    public class CivUIManagerV2 : MonoBehaviour
    {
        public static CivUIManagerV2 Instance { get; private set; }

        [Header("Layer 1: Static UI")]
        public GameObject topBar;
        public GameObject bottomRightPanel;
        public Button nextTurnButton;

        [Header("Layer 2: Modal Dimmer")]
        public GameObject modalDimmer;
        public Button dimmerButton;

        [Header("Layer 3: Dynamic UI")]
        public GameObject unitInfoPanel;
        public GameObject cityProductionMenu;

        [Header("Unit Info Elements")]
        public TextMeshProUGUI unitNameText;
        public TextMeshProUGUI unitHPText;
        public TextMeshProUGUI unitAPText;

        [Header("Top Bar Elements")]
        public TextMeshProUGUI turnText;

        [Header("Worker Build Menu")]
        public GameObject workerBuildContainer;
        public GameObject buildButtonPrefab;

        public UIState currentState { get; private set; } = UIState.Default;
        public CivCity currentSelectedCity;

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
        }

        void Start()
        {
            SetState(UIState.Default);
            if (dimmerButton != null) dimmerButton.onClick.AddListener(() => SetState(UIState.Default));
            if (nextTurnButton != null) nextTurnButton.onClick.AddListener(OnNextTurnClicked);
            
            // Tự động gắn script Leaderboard vào UI chính
            gameObject.AddComponent<CivLeaderboardUI>();
        }

        void Update()
        {
            if (CivGameManager.Instance != null && turnText != null)
            {
                turnText.text = $"Turn: {CivGameManager.Instance.currentTurn} | Gold: 100 | Science: +5 | Culture: +2";
            }
            
            // Liên tục cập nhật thanh Progress Bar nếu đang mở menu Thành phố
            if (currentState == UIState.SelectCity && currentSelectedCity != null)
            {
                RefreshCityQueue(currentSelectedCity);
            }
        }

        public void SetState(UIState newState)
        {
            currentState = newState;

            switch (currentState)
            {
                case UIState.Default:
                    if (topBar) topBar.SetActive(true);
                    if (bottomRightPanel) bottomRightPanel.SetActive(true);
                    if (modalDimmer) modalDimmer.SetActive(false);
                    if (unitInfoPanel) unitInfoPanel.SetActive(false);
                    if (cityProductionMenu) cityProductionMenu.SetActive(false);
                    break;

                case UIState.SelectUnit:
                    if (topBar) topBar.SetActive(true);
                    if (bottomRightPanel) bottomRightPanel.SetActive(true);
                    if (modalDimmer) modalDimmer.SetActive(false);
                    if (unitInfoPanel) unitInfoPanel.SetActive(true);
                    if (cityProductionMenu) cityProductionMenu.SetActive(false);
                    break;

                case UIState.SelectCity:
                    if (topBar) topBar.SetActive(true);
                    if (bottomRightPanel) bottomRightPanel.SetActive(true);
                    if (modalDimmer) modalDimmer.SetActive(true);
                    if (unitInfoPanel) unitInfoPanel.SetActive(false);
                    if (cityProductionMenu) cityProductionMenu.SetActive(true);
                    break;
            }
        }

        public void UpdateUnitStatsOnly(CivUnit unit)
        {
            if (unit == null || unitInfoPanel == null || !unitInfoPanel.activeSelf) return;
            
            // Only update texts
            if (unitHPText != null) unitHPText.text = $"HP: {unit.currentHP}/{unit.maxHP}";
            if (unitAPText != null) unitAPText.text = $"AP: {unit.currentMP}/{unit.maxMovementPoints}";
        }

        public void ShowUnitInfo(CivUnit unit)
        {
            if (unit == null) return;
            if (unitInfoPanel == null) return;

            // Failsafe: Tự động tìm lại nếu mất tham chiếu
            if (workerBuildContainer == null)
            {
                var wbc = unitInfoPanel.transform.Find("WorkerBuildMenu");
                if (wbc != null) workerBuildContainer = wbc.gameObject;
            }
            // Tìm container thực sự (để hỗ trợ nếu người dùng xài Scroll View)
            Transform actualContainer = workerBuildContainer != null ? workerBuildContainer.transform : null;
            if (workerBuildContainer != null)
            {
                ScrollRect sr = workerBuildContainer.GetComponent<ScrollRect>();
                if (sr != null && sr.content != null) actualContainer = sr.content.transform;
            }

            if (buildButtonPrefab == null && actualContainer != null)
            {
                var btn = actualContainer.Find("BuildButtonTemplate");
                if (btn == null) btn = workerBuildContainer.transform.Find("BuildButtonTemplate"); // Dự phòng
                if (btn != null) buildButtonPrefab = btn.gameObject;
            }

            if (unitNameText != null) unitNameText.text = unit.name;
            if (unitHPText != null) 
            {
                unitHPText.text = $"HP: {unit.currentHP}/{unit.maxHP}";
                Debug.Log($"<color=orange>[UI Panel]</color> Khung thông tin cập nhật HP của {unit.name}: {unitHPText.text}");
            }
            if (unitAPText != null) unitAPText.text = $"AP: {unit.currentMP}/{unit.maxMovementPoints}";
            
            // Xóa rác cũ trong Menu Build
            if (actualContainer != null)
            {
                foreach (Transform child in actualContainer)
                {
                    if (child.gameObject != buildButtonPrefab) Destroy(child.gameObject);
                }
                workerBuildContainer.SetActive(false); // Vẫn tắt object gốc
            }

            // Nếu là Worker, sinh ra các nút xây dựng
            if (unit.unitType == UnitType.Worker && actualContainer != null && buildButtonPrefab != null)
            {
                workerBuildContainer.SetActive(true);
                
                // Load tất cả các công trình có sẵn trong mục Resources
                var availableImprovements = Resources.LoadAll<CivImprovementData>("MiniCivData/Improvements");
                
                if (availableImprovements != null)
                {
                    foreach (var improvement in availableImprovements)
                    {
                        GameObject btnObj = Instantiate(buildButtonPrefab, actualContainer);
                        btnObj.GetComponentInChildren<TextMeshProUGUI>().text = $"{improvement.improvementName}\n({improvement.turnsToBuild} Turns)";
                        btnObj.SetActive(true); // Nhớ bật lên vì Prefab mặc định bị ẩn
                        
                        Button btn = btnObj.GetComponent<Button>();
                        btn.onClick.AddListener(() => 
                        {
                            if (CivGameManager.Instance != null && CivGameManager.Instance.mapEntity != null)
                            {
                                Vector3Int tilePos = CivGameManager.Instance.mapEntity.Tile(unit.transform.position).Position;
                                unit.StartBuilding(improvement, tilePos);
                                HideUnitInfo(); // Tắt bảng sau khi ra lệnh xây
                            }
                        });
                    }
                }
            }
            // Nếu là Settler, sinh ra nút "Lập Thành Phố"
            else if (unit.unitType == UnitType.Settler && actualContainer != null && buildButtonPrefab != null)
            {
                workerBuildContainer.SetActive(true);
                
                GameObject btnObj = Instantiate(buildButtonPrefab, actualContainer);
                btnObj.GetComponentInChildren<TextMeshProUGUI>().text = "Lập Thành Phố\n(Tiêu hao Settler)";
                btnObj.SetActive(true);
                
                Button btn = btnObj.GetComponent<Button>();
                btn.onClick.AddListener(() => 
                {
                    if (CivGameManager.Instance != null && CivGameManager.Instance.cityPrefab != null)
                    {
                        unit.FoundCity(CivGameManager.Instance.cityPrefab);
                        HideUnitInfo();
                    }
                    else
                    {
                        Debug.LogWarning("<color=orange>Bạn chưa gán City Prefab vào CivGameManager!</color>");
                    }
                });
            }
            else if (workerBuildContainer != null)
            {
                workerBuildContainer.SetActive(false);
            }

            SetState(UIState.SelectUnit);
        }

        public void HideUnitInfo()
        {
            if (currentState == UIState.SelectUnit)
            {
                SetState(UIState.Default);
            }
        }

        public void ShowCityInfo(CivCity city)
        {
            if (city == null || cityProductionMenu == null) return;

            // Tính số Búa mỗi lượt
            int prodPerTurn = 0;
            if (CivTileManager.Instance != null)
            {
                var t = CivGameManager.Instance.mapEntity.Tile(city.transform.position);
                var tiles = CivGameManager.Instance.mapEntity.Area(t.Position, city.cityRadius);
                foreach (var pos in tiles)
                {
                    var civTile = CivTileManager.Instance.GetCivTile(pos);
                    if (civTile != null && civTile.ownerFactionId == city.factionId && civTile.terrainData != null)
                        prodPerTurn += civTile.terrainData.yields.Production;
                }
            }
            if (prodPerTurn <= 0) prodPerTurn = 1;

            // Cập nhật Header
            var header = cityProductionMenu.transform.Find("HeaderTitle");
            if (header != null)
            {
                header.gameObject.SetActive(true);
                var txt = header.GetComponent<TextMeshProUGUI>();
                if (txt != null)
                {
                    txt.text = $"THÀNH PHỐ {city.name.ToUpper()}\nSản lượng: {prodPerTurn} Búa/Lượt";
                }
            }

            // Xóa rác cũ trong Available List
            var scroll = cityProductionMenu.transform.Find("AvailableList_ScrollRect");
            Transform content = null;
            if (scroll != null)
            {
                scroll.gameObject.SetActive(true);
                var sr = scroll.GetComponent<ScrollRect>();
                if (sr != null && sr.content != null) content = sr.content;
            }

            if (content != null && buildButtonPrefab != null)
            {
                foreach (Transform child in content) Destroy(child.gameObject);

                var buildables = Resources.LoadAll<BuildableItemData>("MiniCivData/BuildableItems");
                if (buildables != null)
                {
                    foreach (var item in buildables)
                    {
                        GameObject btnObj = Instantiate(buildButtonPrefab, content);
                        int turns = Mathf.CeilToInt((float)item.productionCost / prodPerTurn);
                        btnObj.GetComponentInChildren<TextMeshProUGUI>().text = $"{item.itemName}\n({turns} Turns)";
                        btnObj.SetActive(true);

                        Button btn = btnObj.GetComponent<Button>();
                        btn.onClick.AddListener(() => 
                        {
                            // Ưu tiên đưa lên đúc ngay lập tức (xóa cái cũ)
                            city.productionQueue.Clear();
                            city.productionQueue.Add(item);
                            city.currentProductionProgress = 0; // Reset lại búa
                            
                            RefreshCityQueue(city);
                            // Tự động đóng menu để trả lại không gian màn hình
                            SetState(UIState.Default);
                        });
                    }
                }
            }

            currentSelectedCity = city;
            RefreshCityQueue(city);
            SetState(UIState.SelectCity);
        }

        private void RefreshCityQueue(CivCity city)
        {
            if (cityProductionMenu == null) return;
            var queuePanel = cityProductionMenu.transform.Find("ProductionQueue");
            if (queuePanel == null) return;
            queuePanel.gameObject.SetActive(true);

            var qTitle = queuePanel.Find("QueueTitle");
            if (qTitle != null) qTitle.gameObject.SetActive(true);
            
            // Hỗ trợ cả trường hợp bạn đã lồng ProgressBar vào trong ProgressBarBack
            var progBar = queuePanel.Find("ProgressBar");
            if (progBar == null) progBar = queuePanel.Find("ProgressBarBack/ProgressBar");
            
            if (progBar != null) progBar.gameObject.SetActive(true);

            if (city.productionQueue.Count > 0)
            {
                BuildableItemData currentItem = city.productionQueue[0];
                if (qTitle != null) qTitle.GetComponent<TextMeshProUGUI>().text = $"ĐANG ĐÚC:\n{currentItem.itemName}";
                
                if (progBar != null)
                {
                    Image img = progBar.GetComponent<Image>();
                    if (img != null)
                    {
                        // SỬA LỖI CỐT LÕI: Unity KHÔNG cho phép dùng Image.Type.Filled nếu img.sprite == null!
                        // Do đó ta mượn tạm Sprite của nút Build để nhét vào làm nền cho thanh Progress Bar.
                        if (img.sprite == null && buildButtonPrefab != null)
                        {
                            var btnImg = buildButtonPrefab.GetComponent<Image>();
                            if (btnImg != null) img.sprite = btnImg.sprite;
                        }

                        if (img.type != Image.Type.Filled)
                        {
                            img.type = Image.Type.Filled;
                            img.fillMethod = Image.FillMethod.Horizontal;
                            img.fillOrigin = (int)Image.OriginHorizontal.Left;
                        }
                        
                        float percent = (float)city.currentProductionProgress / currentItem.productionCost;
                        img.fillAmount = Mathf.Clamp01(percent);
                    }
                }
            }
            else
            {
                if (qTitle != null) qTitle.GetComponent<TextMeshProUGUI>().text = "ĐANG ĐÚC:\n<Trống>";
                if (progBar != null) progBar.GetComponent<Image>().fillAmount = 0;
            }
        }

        public void ShowCityMenu()
        {
            SetState(UIState.SelectCity);
        }

        private void OnNextTurnClicked()
        {
            if (CivGameManager.Instance != null)
            {
                CivGameManager.Instance.EndPlayerTurn();
            }
        }
    }
}
