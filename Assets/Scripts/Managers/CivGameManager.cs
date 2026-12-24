using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace MiniCiv
{
    public enum GameState
    {
        PlayerTurn,
        AITurn
    }

    public class CivGameManager : MonoBehaviour
    {
        public static CivGameManager Instance;
        public RedBjorn.ProtoTiles.MapEntity mapEntity; // Chứa bản đồ sau khi gen

        [Header("Thông tin Vòng đấu")]
        public GameState currentState;
        public int currentTurn = 1;

        [Header("Tài nguyên Phe Người Chơi (Player)")]
        public int playerGold = 100;
        public int playerScience = 5;
        public int playerCulture = 2;

        [Header("Tài nguyên xây dựng")]
        public GameObject cityPrefab;

        // Quản lý Turn Multiplayer
        private HashSet<int> readyPlayers = new HashSet<int>();

        void Awake()
        {
            if (Instance != null && Instance != this) Destroy(gameObject);
            else Instance = this;
        }

        void Start()
        {
            // Bắt đầu game luôn là lượt của người chơi
            StartPlayerTurn();
        }

        public void StartPlayerTurn()
        {
            currentState = GameState.PlayerTurn;
            Debug.Log($"<color=green>=== BẮT ĐẦU LƯỢT {currentTurn}: NGƯỜI CHƠI ===</color>");
            
            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            foreach (var unit in allUnits)
            {
                if (unit.Object != null && unit.HasStateAuthority)
                {
                    unit.ResetTurn();

                    // --- CƠ CHẾ XÂY DỰNG ---
                    if (unit.unitType == UnitType.Worker && unit.workerState == WorkerState.Working)
                    {
                        unit.turnsRemaining--;
                        if (unit.turnsRemaining > 0)
                        {
                            // Worker vẫn đang làm việc, trừ sạch MP của lượt này
                            unit.currentMP = 0;
                            Debug.Log($"<color=cyan>[Tiến độ]</color> Thợ xây {unit.name} đang hì hục xây {unit.currentProject.improvementName}. Cần {unit.turnsRemaining} lượt nữa.");
                        }
                        else
                        {
                            CompleteImprovement(unit);
                        }
                    }
                }
            }

            // Gọi tất cả Thành phố của Player để thu hoạch tài nguyên (Thuế, Lương thực...) và Sản xuất đồ
            var allCities = FindObjectsByType<CivCity>(FindObjectsSortMode.None);
            foreach (var city in allCities)
            {
                if (city.Object != null && city.Object.HasStateAuthority)
                {
                    city.CollectYields();
                    city.ProcessProduction();
                }
            }
        }

        private void CompleteImprovement(CivUnit worker)
        {
            var project = worker.currentProject;
            var tilePos = worker.targetTile;
            var civTile = CivTileManager.Instance.GetCivTile(tilePos);

            if (civTile != null)
            {
                bool isRoadOrBridge = project.improvementName.ToLower().Contains("path") || project.improvementName.ToLower().Contains("bridge");
                CivMapGenerator mapGen = Object.FindFirstObjectByType<CivMapGenerator>();
                Transform mapTransform = mapGen != null ? mapGen.transform : null;

                // --- TỰ ĐỘNG CHUYỂN ĐỔI THÀNH ĐỒNG BẰNG NẾU XÂY NHÀ ---
                if (!isRoadOrBridge && mapGen != null)
                {
                    // Chuyển dữ liệu sang Grassland
                    civTile.terrainData = Object.Instantiate(mapGen.grassData);
                    
                    // Chuyển hình ảnh sang Grassland
                    if (civTile.visualObject != null)
                    {
                        Destroy(civTile.visualObject);
                        Vector3 worldPosBase = mapEntity.WorldPosition(tilePos);
                        GameObject grassPrefab = mapGen.activeTheme.GetPrefab(TerrainType.Grassland);
                        civTile.visualObject = Instantiate(grassPrefab, worldPosBase, Quaternion.Euler(0, 30f, 0), mapTransform);
                        
                        // Xóa các Ảo Ảnh cũ
                        if (civTile.ghostLeftObj != null) Destroy(civTile.ghostLeftObj);
                        if (civTile.ghostRightObj != null) Destroy(civTile.ghostRightObj);
                        
                        // Đúc lại Ảo Ảnh Bãi Cỏ mới
                        GameObject ghostLeftMap = GameObject.Find("GhostMap_Left");
                        GameObject ghostRightMap = GameObject.Find("GhostMap_Right");
                        if (ghostLeftMap != null)
                        {
                            var gLeft = Instantiate(civTile.visualObject, ghostLeftMap.transform);
                            gLeft.transform.localPosition = civTile.visualObject.transform.localPosition;
                            Destroy(gLeft.GetComponent<Collider>());
                            civTile.ghostLeftObj = gLeft;
                        }
                        if (ghostRightMap != null)
                        {
                            var gRight = Instantiate(civTile.visualObject, ghostRightMap.transform);
                            gRight.transform.localPosition = civTile.visualObject.transform.localPosition;
                            Destroy(gRight.GetComponent<Collider>());
                            civTile.ghostRightObj = gRight;
                        }
                    }
                }
                else
                {
                    // Tách riêng dữ liệu ô này khỏi ScriptableObject dùng chung (Nếu chưa tách lúc StartBuilding)
                    if (!civTile.terrainData.name.EndsWith("(Clone)"))
                    {
                        civTile.terrainData = Object.Instantiate(civTile.terrainData);
                    }
                }

                // 1. Gỡ chốt đất
                civTile.terrainData.IsBeingWorked = false;
                
                // 2. Ghi nhận công trình vào Database
                civTile.terrainData.CurrentImprovement = project;
                civTile.terrainData.yields.Food += project.yieldBonus.Food;
                civTile.terrainData.yields.Production += project.yieldBonus.Production;
                civTile.terrainData.yields.Gold += project.yieldBonus.Gold;

                // 3. Xử lý Model Lục giác cũ (Phá đi nếu xây Đường hoặc Cầu)
                if (isRoadOrBridge)
                {
                    if (civTile.visualObject != null) Destroy(civTile.visualObject);
                    if (civTile.ghostLeftObj != null) Destroy(civTile.ghostLeftObj);
                    if (civTile.ghostRightObj != null) Destroy(civTile.ghostRightObj);
                }

                // 4. Instantiate Model Farm/Mine/Nhà mới
                if (project.modelPrefab != null)
                {
                    Vector3 worldPos = mapEntity.WorldPosition(tilePos);

                    // Nếu là nhà, đẩy lên trên 0.2f để không bị chìm xuống đất
                    float yOffset = isRoadOrBridge ? 0f : 0.2f; 
                    Vector3 spawnPos = worldPos + new Vector3(0, yOffset, 0);

                    GameObject newVisual = Instantiate(project.modelPrefab, spawnPos, Quaternion.Euler(new Vector3(0, 30f, 0)), mapTransform);
                    
                    // Nếu là đường thì thay thế visualObject cũ
                    if (isRoadOrBridge)
                    {
                        civTile.visualObject = newVisual;
                    }
                    else
                    {
                        // Nếu là nhà thì đặt nó làm con của ô đất
                        if (civTile.visualObject != null)
                        {
                            newVisual.transform.SetParent(civTile.visualObject.transform);
                        }
                    }
                    
                    // Chỉ thêm Collider nếu đó là Đường/Cầu (do đã phá đất cũ). Nhà cửa thì xài ké Collider của bãi cỏ bên dưới.
                    if (isRoadOrBridge)
                    {
                        var mc = newVisual.AddComponent<MeshCollider>();
                        mc.convex = true;
                    }

                    // 5. Đúc Ảo Ảnh
                    if (mapGen != null)
                    {
                        GameObject ghostLeft = GameObject.Find("GhostMap_Left");
                        GameObject ghostRight = GameObject.Find("GhostMap_Right");
                        if (ghostLeft != null)
                        {
                            var cLeft = Instantiate(newVisual, ghostLeft.transform);
                            cLeft.transform.localPosition = newVisual.transform.localPosition;
                            // Sửa lỗi: Lấy đúng localPosition vì ghost map đã bị dịch chuyển
                            if (!isRoadOrBridge && civTile.ghostLeftObj != null)
                            {
                                cLeft.transform.SetParent(civTile.ghostLeftObj.transform);
                                cLeft.transform.localPosition = new Vector3(0, yOffset, 0);
                            }
                            
                            Destroy(cLeft.GetComponent<Collider>());
                            if (isRoadOrBridge) civTile.ghostLeftObj = cLeft;
                        }
                        if (ghostRight != null)
                        {
                            var cRight = Instantiate(newVisual, ghostRight.transform);
                            cRight.transform.localPosition = newVisual.transform.localPosition;
                            if (!isRoadOrBridge && civTile.ghostRightObj != null)
                            {
                                cRight.transform.SetParent(civTile.ghostRightObj.transform);
                                cRight.transform.localPosition = new Vector3(0, yOffset, 0);
                            }
                            
                            Destroy(cRight.GetComponent<Collider>());
                            if (isRoadOrBridge) civTile.ghostRightObj = cRight;
                        }
                    }

                    Debug.Log($"<color=green>[KHÁNH THÀNH]</color> {worker.name} đã xây xong {project.improvementName} tại {tilePos}!");
                }
            }

            // Tắt Animation
            worker.FinishBuildingAnimation();

            // Giải phóng thợ xây
            worker.workerState = WorkerState.Idle;
            worker.currentProject = null;
        }

        // Hàm này sẽ được gọi khi một người chơi ấn NEXT TURN (Gửi từ CivUnit qua RPC)
        public void PlayerDeclaredReady(int playerId)
        {
            readyPlayers.Add(playerId);
            int activeCount = 1;
            if (MiniCiv_NetworkManager.Instance != null && MiniCiv_NetworkManager.Instance.Runner != null)
            {
                activeCount = MiniCiv_NetworkManager.Instance.Runner.ActivePlayers.Count();
            }
            
            Debug.Log($"<color=yellow>[Turn Sync]</color> Người chơi {playerId} đã sẵn sàng. ({readyPlayers.Count}/{activeCount})");

            if (readyPlayers.Count >= activeCount && activeCount > 0)
            {
                readyPlayers.Clear();
                AdvanceTurnLocal();
            }
        }

        public void CheckTurnReadinessOnPlayerLeft(int leftPlayerId)
        {
            if (readyPlayers.Contains(leftPlayerId))
            {
                readyPlayers.Remove(leftPlayerId);
            }
            
            int activeCount = 1;
            if (MiniCiv_NetworkManager.Instance != null && MiniCiv_NetworkManager.Instance.Runner != null)
            {
                activeCount = MiniCiv_NetworkManager.Instance.Runner.ActivePlayers.Count();
            }
            
            Debug.Log($"<color=yellow>[Turn Sync]</color> Một người chơi đã thoát. Kiểm tra lại sẵn sàng: ({readyPlayers.Count}/{activeCount})");

            if (readyPlayers.Count >= activeCount && activeCount > 0)
            {
                readyPlayers.Clear();
                AdvanceTurnLocal();
            }
        }

        // Hàm này được gọi khi bạn bấm nút "NEXT TURN" trên UI
        public void EndPlayerTurn()
        {
            if (currentState != GameState.PlayerTurn) return;

            // Chặn bấm nhiều lần
            if (MiniCiv_NetworkManager.Instance != null && MiniCiv_NetworkManager.Instance.Runner != null)
            {
                int myId = MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId;
                if (readyPlayers.Contains(myId))
                {
                    Debug.Log("<color=orange>[UI]</color> Bạn đã ấn Next Turn rồi! Đang chờ người khác...");
                    return;
                }
            }

            // Tìm một lính của mình để gửi tín hiệu qua mạng
            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            foreach (var unit in allUnits)
            {
                if (unit.Object != null && unit.HasStateAuthority)
                {
                    unit.Rpc_BroadcastNextTurn(MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId);
                    
                    // Offline fallback (nếu chơi 1 mình thì activeCount = 1 nên nó sẽ qua lượt ngay lập tức)
                    return; 
                }
            }

            // Nếu không có lính nào, đánh chạy offline
            AdvanceTurnLocal();
        }

        public void AdvanceTurnLocal()
        {
            // Chuyển quyền điều khiển cho AI
            currentState = GameState.AITurn;
            Debug.Log($"<color=red>=== LƯỢT {currentTurn}: MÁY (AI) ĐANG TÍNH TOÁN... ===</color>");

            // Kích hoạt não bộ của AI
            if (CivAIController.Instance != null)
            {
                CivAIController.Instance.PlayTurn();
            }
            else
            {
                // (Tạm thời giả lập AI suy nghĩ mất 1 giây rồi tự động End Turn nếu chưa có AI)
                Invoke(nameof(EndAITurn), 1.0f);
            }
        }

        public void EndAITurn()
        {
            // AI đã đi xong, kết thúc 1 chu kỳ, vòng lặp trở lại Người chơi ở Turn tiếp theo
            currentTurn++;
            StartPlayerTurn();
        }
    }
}
