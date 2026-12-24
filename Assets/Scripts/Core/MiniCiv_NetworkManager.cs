using UnityEngine;
using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using System;
using System.Linq;

namespace MiniCiv
{
    public class MiniCiv_NetworkManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        public static MiniCiv_NetworkManager Instance;
        private NetworkRunner _runner;
        public NetworkRunner Runner => _runner;

        [Header("Prefabs")]
        public NetworkObject playerCommanderPrefab; // LÃ­nh khởi đầu (Settler/TÆ°á»›ng) của ngÆ°á»i chơi

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private async void Start()
        {
            // Táº¡m thá»i auto-connect khi báº¯t đầu Ä‘á»ƒ test
            await StartMultiplayerSession("MiniCiv_Arena");
        }

        public async System.Threading.Tasks.Task StartMultiplayerSession(string roomName)
        {
            _runner = gameObject.GetComponent<NetworkRunner>();
            if (_runner == null)
            {
                _runner = gameObject.AddComponent<NetworkRunner>();
            }

            _runner.AddCallbacks(this);
            _runner.ProvideInput = true;

            Debug.Log($"<color=cyan>[Network]</color> Đang kết nối vào phòng: {roomName}...");

            var result = await _runner.StartGame(new StartGameArgs()
            {
                GameMode = GameMode.Shared,
                SessionName = roomName,
                AuthValues = new Fusion.Photon.Realtime.AuthenticationValues(System.Guid.NewGuid().ToString())
                // Táº¡m thá» i táº¯t SceneManager Ä‘á»ƒ xem cÃ³ pháº£i nÃ³ gÃ¢y lá»—i hay khÃ´ng
                // SceneManager = gameObject.GetComponent<NetworkSceneManagerDefault>() ?? gameObject.AddComponent<NetworkSceneManagerDefault>()
            });

            if (result.Ok)
            {
                Debug.Log("<color=green>[Network - Thành công]</color> Đã vào phòng thành công!");
            }
            else
            {
                // ThÃªm log cá»±c ká»³ chi tiáº¿t
                string errMsg = "";
                try { errMsg = result.ErrorMessage; } catch {}
                
                Debug.LogError($"<color=red>[Network - Thất bại]</color> Lỗi kết nối: {result.ShutdownReason} | Chi tiết: {errMsg}");
                if (result.ShutdownReason == ShutdownReason.Error) {
                    Debug.LogError($"<color=orange>[Gá»£i Ã½ Fix]</color> Lá»—i Error thÆ°á»ng do: 1. AppID khÃ´ng pháº£i Fusion (dÃ¹ng nháº§m PUN). 2. CÃ³ script nÃ o Ä‘Ã³ đã Destroy(NetworkRunner). 3. Lá»—i máº¡ng Photon.");
                }
            }
        }

        // --- CALLBACKS Cá»¦A FUSION ---
        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (player == runner.LocalPlayer)
            {
                Debug.Log($"<color=green>[Spawn]</color> Bạn đã tham gia! Chờ tải map...");
                StartCoroutine(WaitAndSpawnInitialUnits(runner, player));
            }
        }

        private System.Collections.IEnumerator WaitAndSpawnInitialUnits(NetworkRunner runner, PlayerRef player)
        {
            CivMapGenerator mapGen = null;
            while (mapGen == null)
            {
                mapGen = UnityEngine.Object.FindFirstObjectByType<CivMapGenerator>();
                yield return new WaitForSeconds(0.5f);
            }

            var map = CivGameManager.Instance != null ? CivGameManager.Instance.mapEntity : null;
            while (map == null)
            {
                map = CivGameManager.Instance != null ? CivGameManager.Instance.mapEntity : null;
                yield return new WaitForSeconds(0.5f);
            }

            if (mapGen != null && mapGen.playerSettlerPrefab != null)
            {
                int offset = (runner.ActivePlayers.Count() - 1) * 3;
                Vector3Int approximatePos = new Vector3Int(offset, offset, 0);
                Vector3 tempWorld = map.WorldPosition(approximatePos);
                var snappedTile = map.Tile(tempWorld);
                Vector3Int centerPos = snappedTile != null ? snappedTile.Position : approximatePos;
                SpawnUnit(runner, player, mapGen.playerSettlerPrefab, centerPos, map, UnitType.Settler);
                var neighbors = map.Area(centerPos, 2);
                System.Collections.Generic.List<Vector3Int> availableSpots = new System.Collections.Generic.List<Vector3Int>();
                foreach (var n in neighbors)
                {
                    if (n == centerPos) continue;
                    var civTile = CivTileManager.Instance.GetCivTile(n);
                    if (civTile != null && civTile.terrainData.terrainType != TerrainType.Water && civTile.terrainData.terrainType != TerrainType.Mountain)
                    {
                        availableSpots.Add(n);
                    }
                }
                
                if (availableSpots.Count >= 2)
                {
                    SpawnUnit(runner, player, mapGen.playerWarriorPrefab, availableSpots[0], map, UnitType.Warrior);
                    SpawnUnit(runner, player, mapGen.playerWorkerPrefab, availableSpots[1], map, UnitType.Worker);
                }
                else
                {
                    Debug.LogWarning($"<color=orange>[Network]</color> Chỗ quá hẹp!");
                }
                
                Vector3 centerWorldPos = map.WorldPosition(centerPos);
                var cam = UnityEngine.Object.FindFirstObjectByType<CivCameraController>();
                if (cam != null) cam.FocusOn(centerWorldPos);
                
                // Tự động sinh lính AI nếu là Master Client (Host)
                if (runner.IsSharedModeMasterClient)
                {
                    Vector3Int aiApproxPos = new Vector3Int(10, 10, 0); // Vị trí giả định
                    var aiSnappedTile = map.Tile(map.WorldPosition(aiApproxPos));
                    Vector3Int aiCenter = aiSnappedTile != null ? aiSnappedTile.Position : aiApproxPos;
                    if (mapGen.aiSettlerPrefab != null)
                        SpawnUnit(runner, PlayerRef.None, mapGen.aiSettlerPrefab, aiCenter, map, UnitType.Settler);
                    var aiNeighbors = map.Area(aiCenter, 2);
                    System.Collections.Generic.List<Vector3Int> aiSpots = new System.Collections.Generic.List<Vector3Int>();
                    foreach (var n in aiNeighbors)
                    {
                        if (n == aiCenter) continue;
                        var civTile = CivTileManager.Instance.GetCivTile(n);
                        if (civTile != null && civTile.terrainData.terrainType != TerrainType.Water && civTile.terrainData.terrainType != TerrainType.Mountain)
                        {
                            aiSpots.Add(n);
                        }
                    }
                    
                    if (aiSpots.Count >= 2)
                    {
                        if (mapGen.aiWarriorPrefab != null) SpawnUnit(runner, PlayerRef.None, mapGen.aiWarriorPrefab, aiSpots[0], map, UnitType.Warrior);
                        if (mapGen.aiWorkerPrefab != null) SpawnUnit(runner, PlayerRef.None, mapGen.aiWorkerPrefab, aiSpots[1], map, UnitType.Worker);
                    }
                }
            }
            else if (playerCommanderPrefab != null)
            {
                int offset = (runner.ActivePlayers.Count() - 1) * 3;
                Vector3Int hexPos = new Vector3Int(offset, offset, 0);
                Vector3 spawnPos = map != null ? map.WorldPosition(hexPos) : Vector3.zero;
                spawnPos.y += 0.5f;
                var unit = runner.Spawn(playerCommanderPrefab, spawnPos, Quaternion.identity, player);
                var civUnit = unit.GetComponent<CivUnit>();
                if (civUnit != null)
                {
                    civUnit.factionId = player != PlayerRef.None ? player.PlayerId : 1;
                    if (map != null) civUnit.Init(map);
                    var cam = UnityEngine.Object.FindFirstObjectByType<CivCameraController>();
                    if (cam != null) cam.FocusOn(spawnPos);
                }
            }
        }
        private void SpawnUnit(NetworkRunner runner, PlayerRef player, GameObject prefab, Vector3Int hexPos, RedBjorn.ProtoTiles.MapEntity map, UnitType type)
        {
            if (prefab == null) 
            {
                Debug.LogWarning($"<color=orange>[Network]</color> Prefab trống, không thể đẻ lính tại {hexPos}.");
                return;
            }
            Vector3 spawnPos = map.WorldPosition(hexPos);
            spawnPos.y += 0.5f;
            var unit = runner.Spawn(prefab, spawnPos, Quaternion.identity, player);
            var civUnit = unit.GetComponent<CivUnit>();
            if (civUnit != null)
            {
                civUnit.factionId = player != PlayerRef.None ? player.PlayerId : 1;
                civUnit.unitType = type; // Đảm bảo đúng loại lính bất kể cấu hình prefab
                Debug.Log($"<color=cyan>[Network]</color> Đã gọi Init cho {prefab.name} tại {hexPos} với loại {type}");
                civUnit.Init(map);
                civUnit.ResetTurn(); // Khắc phục lỗi kẹt MP 0 khi mới sinh ra
            }
            else
            {
                Debug.LogError($"<color=red>[Network]</color> {prefab.name} KHÔNG CÓ component CivUnit!");
            }
        }

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            Debug.Log($"<color=yellow>[Network]</color> Một người chơi vừa thoát.");
            if (CivGameManager.Instance != null)
            {
                CivGameManager.Instance.CheckTurnReadinessOnPlayerLeft(player.PlayerId);
            }
        }

        void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
        void INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
        public void OnInput(NetworkRunner runner, NetworkInput input) { }
        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
        public void OnSceneLoadDone(NetworkRunner runner) { }
        public void OnSceneLoadStart(NetworkRunner runner) { }
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    }
}
