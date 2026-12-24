using UnityEngine;
using System.Collections.Generic;
using RedBjorn.ProtoTiles;

namespace MiniCiv
{
    public enum MapTemplate
    {
        Pangea,     // Lục địa khổng lồ
        Continents, // Vài lục địa rời rạc
        Islands     // Quần đảo mấp mô
    }

    public class CivMapGenerator : MonoBehaviour
    {
        public MapTemplate selectedTemplate;
        public int mapRadius = 10; 

        [Header("Tham chiếu RedBjorn")]
        public MapSettings rbMapSettings;

        [Header("Dữ liệu địa hình (Kéo từ Resources)")]
        public CivTerrainData waterData;
        public CivTerrainData grassData;
        public CivTerrainData forestData;
        public CivTerrainData mountainData;
        public CivTerrainData sandData;

        [Header("Chủ đề Sinh thái (Kéo DefaultTheme vào đây)")]
        public CivBiomeTheme activeTheme;

        [Header("Sửa lỗi xoay (Dành riêng cho model Kenney)")]
        public Vector3 tileRotationOffset = new Vector3(0, 30f, 0); 

        [Header("Tự động Setup Game (Camera, UI, Lính)")]
        public bool autoSetupGame = true;
        
        [Header("Unit Prefabs (Player)")]
        public GameObject playerWarriorPrefab;
        public GameObject playerSettlerPrefab;
        public GameObject playerWorkerPrefab;
        
        [Header("Unit Prefabs (AI)")]
        public GameObject aiWarriorPrefab;
        public GameObject aiSettlerPrefab;
        public GameObject aiWorkerPrefab;

        [Header("Audio & VFX Settings")]
        public AudioClip defaultBGM;
        public AudioClip explosionSFX;
        public AudioClip cannonSFX;
#if UNITY_2020_1_OR_NEWER
        public UnityEngine.VFX.VisualEffectAsset defaultSnowVFX;
        public UnityEngine.VFX.VisualEffectAsset defaultExplosionVFX;
#endif
        public GameObject cityPrefab;

        void Start()
        {
            if (FindFirstObjectByType<CivFogOfWarManager>() == null) gameObject.AddComponent<CivFogOfWarManager>();

            LoadResourcesAutomatically();

            // Tự động sinh map ngay khi bấm Play để test
            MapEntity map = GenerateMapCore();
            
            if (autoSetupGame) 
            {
                AutoSetupGame(map);
            }
        }

        private void LoadResourcesAutomatically()
        {
            // Thử auto-load nếu file có nằm trong Resources (để tránh lỗi null)
            if (waterData == null) waterData = Resources.Load<CivTerrainData>("MiniCivData/Terrain/water");
            if (grassData == null) grassData = Resources.Load<CivTerrainData>("MiniCivData/Terrain/grass");
            if (forestData == null) forestData = Resources.Load<CivTerrainData>("MiniCivData/Terrain/grass-forest");
            if (mountainData == null) mountainData = Resources.Load<CivTerrainData>("MiniCivData/Terrain/stone-mountain");
            if (sandData == null) sandData = Resources.Load<CivTerrainData>("MiniCivData/Terrain/sand");

            if (activeTheme == null) activeTheme = Resources.Load<CivBiomeTheme>("MiniCivData/Themes/DefaultTheme");
        }

        public MapEntity GenerateMapCore()
        {
            // 1. Tạo bản đồ trắng tinh bằng RedBjorn
            MapEntity mapEntity = new MapEntity(rbMapSettings, null);

            // 2. Phân bổ địa hình ngẫu nhiên (Perlin Noise)
            float seedX = Random.Range(0f, 1000f);
            float seedY = Random.Range(0f, 1000f);
            
            float landMassThreshold = 0.4f;
            float scale = 0.15f;

            switch (selectedTemplate)
            {
                case MapTemplate.Pangea:
                    landMassThreshold = 0.25f; // Đất liền rộng lớn (giảm nước)
                    scale = 0.1f;
                    break;
                case MapTemplate.Continents:
                    landMassThreshold = 0.45f; // Nhiều đất hơn một chút
                    scale = 0.15f;
                    break;
                case MapTemplate.Islands:
                    landMassThreshold = 0.60f; // Vẫn nhiều biển nhưng có chỗ để đứng
                    scale = 0.25f;
                    break;
            }

            // 3. Quét toàn bộ lưới để tô màu
            var allTiles = mapEntity.Area(Vector3Int.zero, mapRadius);

            foreach (var pos in allTiles)
            {
                TileEntity tile = mapEntity.Tile(pos);
                if (tile == null) continue;

                float noiseVal = Mathf.PerlinNoise(pos.x * scale + seedX, pos.z * scale + seedY);
                CivTerrainData selectedData = null;

                // Quy tắc độ cao: Nước < Cát (Bãi biển) < Cỏ < Rừng < Núi
                if (noiseVal > landMassThreshold)
                {
                    // Vùng đệm ven biển (Nếu noiseVal nằm sát mép biên giới Nước)
                    if (noiseVal < landMassThreshold + 0.08f)
                    {
                        selectedData = sandData;
                    }
                    else
                    {
                        float detailNoise = Mathf.PerlinNoise(pos.x * 0.3f + seedX, pos.z * 0.3f + seedY);
                        if (detailNoise > 0.85f) selectedData = mountainData; // Cực kỳ ít núi
                        else if (detailNoise > 0.55f) selectedData = forestData; // Rừng vừa phải
                        else selectedData = grassData; // Cỏ bao la
                    }
                }
                else
                {
                    selectedData = waterData;
                }

                // Chống Null nếu Resource chưa có
                if (selectedData == null) selectedData = grassData;

                GameObject prefabToSpawn = null;
                if (activeTheme != null)
                {
                    // Lấy variation seed dựa trên PerlinNoise khác để tạo cụm (clustering)
                    float variationNoise = Mathf.PerlinNoise(pos.x * 0.8f + seedX, pos.z * 0.8f + seedY);
                    prefabToSpawn = activeTheme.GetPrefab(selectedData.terrainType, variationNoise);
                }

                GameObject visual = null;
                if (prefabToSpawn != null)
                {
                    Vector3 worldPos = mapEntity.WorldPosition(tile.Position);
                    // (Lưu ý: Nếu FBX của Kenney bị chìm, bạn có thể tự cộng thêm worldPos.y ở đây)
                    
                    visual = Instantiate(prefabToSpawn, worldPos, Quaternion.Euler(tileRotationOffset), transform);
                    visual.name = $"Hex_{pos.x}_{pos.y}_{pos.z} ({selectedData.terrainType})";
                    
                    // Tự động gắn MeshCollider để sau này click chuột Raycast trúng được mặt đất
                    if (visual.GetComponent<Collider>() == null)
                    {
                        var mc = visual.AddComponent<MeshCollider>();
                        mc.convex = true; // Phòng trường hợp model FBX quá phức tạp
                    }
                }

                // 5. Đăng ký vào sổ hộ khẩu CivTileManager
                if (CivTileManager.Instance != null)
                {
                    CivTileManager.Instance.RegisterTile(tile, selectedData, visual);
                }
            }

            // Gửi bản đồ sang GameManager để quản lý
            if (CivGameManager.Instance != null)
            {
                CivGameManager.Instance.mapEntity = mapEntity;
            }

            CreateVisualGhostMaps();

            return mapEntity;
        }

        public float worldWidthOffset = 120f; // 80 cột * 1.5 spacing

        private void CreateVisualGhostMaps()
        {
            GameObject ghostLeft = new GameObject("GhostMap_Left");
            GameObject ghostRight = new GameObject("GhostMap_Right");

            // RedBjorn HexFlat spacing cho X: khoảng cách giữa 2 cột là 1.5 * size
            // Map mới có 80 cột (từ -40 đến 39)
            // Offset chính xác trong thế giới 3D là worldWidthOffset
            Vector3 offsetVector = new Vector3(worldWidthOffset, 0, 0);

            // Đưa vào thư mục cho gọn
            ghostLeft.transform.SetParent(this.transform);
            ghostRight.transform.SetParent(this.transform);

            ghostLeft.transform.localPosition = -offsetVector;
            ghostRight.transform.localPosition = offsetVector;

            // Đưa vào thư mục cho gọn
            ghostLeft.transform.SetParent(this.transform);
            ghostRight.transform.SetParent(this.transform);

            // Clone toàn bộ Mesh từ bản đồ gốc
            foreach (Transform child in this.transform)
            {
                if (child.name.StartsWith("Hex_"))
                {
                    var cLeft = Instantiate(child.gameObject, ghostLeft.transform);
                    var cRight = Instantiate(child.gameObject, ghostRight.transform);

                    cLeft.transform.localPosition = child.localPosition;
                    cRight.transform.localPosition = child.localPosition;

                    // Đồng bộ lưu vết vào CivTileManager để sau này đổi màu lãnh thổ
                    Vector3Int pos = RedBjorn.ProtoTiles.HexFlat.ToHexagonal(child.localPosition, RedBjorn.ProtoTiles.GridAxis.XZ, 1f);
                    var civTile = CivTileManager.Instance.GetCivTile(pos);
                    if (civTile != null)
                    {
                        civTile.ghostLeftObj = cLeft;
                        civTile.ghostRightObj = cRight;
                    }
                }
            }
        }

        // Tự động cấu hình mọi thứ để người chơi có thể test ngay lập tức
        public void AutoSetupGame(MapEntity mapEntity)
        {
            // 1. Ép cứng giới hạn Z cho Camera để không bao giờ lia lên quá cao thấy Void
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                var camCtrl = mainCam.GetComponent<CivCameraController>();
                if (camCtrl == null) camCtrl = mainCam.gameObject.AddComponent<CivCameraController>();

                // Luôn đảm bảo góc quay 60 độ nhìn xuống bản đồ
                mainCam.transform.rotation = Quaternion.Euler(60, 0, 0); 
                
                // Tránh trường hợp Camera đang ở sát mặt đất (Y=0)
                if (mainCam.transform.position.y < 10f) 
                {
                    mainCam.transform.position = new Vector3(0, 15f, -10f); 
                }
                
                camCtrl.FocusOn(mapEntity.WorldPosition(Vector3Int.zero)); // Tập trung vào tâm map

                // Không ép cứng minZ/maxZ nữa để tôn trọng thông số người chơi chỉnh trên Inspector
            }

            // 2. Tự động Add các Trọng tài (GameManager, UI, AI, PlayerController, Audio, VFX, Blur)
            if (Object.FindFirstObjectByType<CivGameManager>() == null) gameObject.AddComponent<CivGameManager>();
            if (Object.FindFirstObjectByType<CivPlayerController>() == null) gameObject.AddComponent<CivPlayerController>();
            if (Object.FindFirstObjectByType<CivAIController>() == null) gameObject.AddComponent<CivAIController>();
            if (Object.FindFirstObjectByType<CivBlurManager>() == null) gameObject.AddComponent<CivBlurManager>();

            if (Object.FindFirstObjectByType<CivAudioManager>() == null)
            {
                var audioMgr = gameObject.AddComponent<CivAudioManager>();
                audioMgr.bgmClip = defaultBGM;
                audioMgr.sfxExplosion = explosionSFX;
                audioMgr.sfxCannon = cannonSFX;
            }

            if (Object.FindFirstObjectByType<CivVFXManager>() == null)
            {
                var vfxMgr = gameObject.AddComponent<CivVFXManager>();
#if UNITY_2020_1_OR_NEWER
                vfxMgr.explosionAsset = defaultExplosionVFX;
                vfxMgr.snowAsset = defaultSnowVFX;
#endif
                vfxMgr.InitSnow(); // Khởi tạo tuyết rơi toàn cầu
            }

            CivGameManager.Instance.mapEntity = mapEntity;
            if (cityPrefab != null) CivGameManager.Instance.cityPrefab = cityPrefab;
            
            occupiedSpawnTiles.Clear();

            // Tắt Spawn lính tự động kiểu Offline để nhường cho NetworkManager
            // SpawnFactionStartUnits(0, Color.blue, mapEntity);
            // SpawnFactionStartUnits(1, Color.red, mapEntity);

            // Focus Camera vào Người chơi ở đầu game
            var allUnits = Object.FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            foreach(var u in allUnits) {
                if (u.factionId == 0 && u.unitType == UnitType.Settler) {
                    var cam = Object.FindFirstObjectByType<CivCameraController>();
                    if (cam != null) cam.FocusOn(u.transform.position);
                    break;
                }
            }
        }

        private List<Vector3Int> occupiedSpawnTiles = new List<Vector3Int>();

        private void SpawnFactionStartUnits(int factionId, Color color, MapEntity map)
        {
            System.Collections.Generic.List<Vector3Int> validCenters = new System.Collections.Generic.List<Vector3Int>();
            var allTiles = map.Area(Vector3Int.zero, mapRadius);
            
            // Quét cả bản đồ tìm bãi cỏ chưa ai chiếm làm Trung tâm
            foreach (var pos in allTiles)
            {
                var civTile = CivTileManager.Instance.GetCivTile(pos);
                if (civTile != null && civTile.terrainData.terrainType == TerrainType.Grassland && civTile.ownerFactionId == -1)
                {
                    bool isSafe = true;
                    foreach (var occ in occupiedSpawnTiles)
                    {
                        // GIẢM KHOẢNG CÁCH TỪ 15f XUỐNG 3f ĐỂ TEST
                        if (Vector3Int.Distance(pos, occ) < 3f) 
                        {
                            isSafe = false;
                            break;
                        }
                    }

                    if (isSafe) validCenters.Add(pos);
                }
            }

            if (validCenters.Count == 0) return; // Hết bãi cỏ
            
            Vector3Int centerPos;
            // NẾU LÀ ĐỊCH (FACTION 1), ÉP NÓ SINH RA Ở VỊ TRÍ GẦN NGƯỜI CHƠI NHẤT CÓ THỂ (ĐỂ TEST)
            if (factionId == 1 && occupiedSpawnTiles.Count > 0)
            {
                Vector3Int playerPos = occupiedSpawnTiles[0];
                validCenters.Sort((a, b) => Vector3Int.Distance(playerPos, a).CompareTo(Vector3Int.Distance(playerPos, b)));
                centerPos = validCenters[0]; 
            }
            else
            {
                centerPos = validCenters[Random.Range(0, validCenters.Count)];
            }
            occupiedSpawnTiles.Add(centerPos); // Đánh dấu đã có phe chiếm cứ

            // Sinh Settler ở trung tâm
            SpawnUnitAt(factionId, UnitType.Settler, color, map, centerPos);

            // Tìm bãi đất xung quanh để sinh Warrior và Worker
            // Tăng bán kính quét lên 5 ô và cho phép đứng trên Rừng, Đồi (miễn không phải Nước/Núi)
            var neighbors = map.Area(centerPos, 5);
            System.Collections.Generic.List<Vector3Int> availableSpots = new System.Collections.Generic.List<Vector3Int>();
            foreach (var n in neighbors)
            {
                if (n == centerPos) continue;
                var civTile = CivTileManager.Instance.GetCivTile(n);
                if (civTile != null && 
                    civTile.terrainData.terrainType != TerrainType.Water && 
                    civTile.terrainData.terrainType != TerrainType.Mountain)
                {
                    availableSpots.Add(n);
                }
            }

            if (availableSpots.Count >= 2)
            {
                // Sắp xếp các ô ưu tiên gần trung tâm nhất
                availableSpots.Sort((a, b) => Vector3Int.Distance(centerPos, a).CompareTo(Vector3Int.Distance(centerPos, b)));
                
                SpawnUnitAt(factionId, UnitType.Warrior, color, map, availableSpots[0]);
                SpawnUnitAt(factionId, UnitType.Worker, color, map, availableSpots[1]);
            }
            else
            {
                Debug.LogWarning($"<color=red>Bản đồ quá chật chội, không đủ đất để sinh Warrior và Worker cho Faction {factionId}!</color>");
            }
        }

        private void SpawnUnitAt(int factionId, UnitType type, Color color, MapEntity map, Vector3Int spawnPos)
        {
            occupiedSpawnTiles.Add(spawnPos); // Đánh dấu đã có lính đứng

            Vector3 worldPos = map.WorldPosition(spawnPos);
            
            GameObject prefabToSpawn = null;
            if (factionId == 0 && type == UnitType.Warrior) prefabToSpawn = playerWarriorPrefab;
            else if (factionId == 0 && type == UnitType.Settler) prefabToSpawn = playerSettlerPrefab;
            else if (factionId == 0 && type == UnitType.Worker) prefabToSpawn = playerWorkerPrefab;
            else if (factionId == 1 && type == UnitType.Warrior) prefabToSpawn = aiWarriorPrefab;
            else if (factionId == 1 && type == UnitType.Settler) prefabToSpawn = aiSettlerPrefab;
            else if (factionId == 1 && type == UnitType.Worker) prefabToSpawn = aiWorkerPrefab;

            GameObject unitObj;
            if (prefabToSpawn != null)
            {
                var civTile = CivTileManager.Instance.GetCivTile(spawnPos);
                string terrainName = (civTile != null && civTile.terrainData != null) ? civTile.terrainData.terrainType.ToString() : "Unknown";

                unitObj = Instantiate(prefabToSpawn);
                unitObj.transform.position = map.WorldPosition(spawnPos);
                
                CivUnit unit = unitObj.GetComponent<CivUnit>();
                if (unit != null)
                {
                    unit.factionId = factionId;
                    unit.unitType = type;
                    unit.name = $"Faction {factionId} - {type}";
                    unit.transform.SetParent(this.transform);
                }

                Debug.Log($"<color=cyan>[Khởi Tạo]</color> Đã thả <color=yellow>{type}</color> của Faction {factionId} tại ô {spawnPos} (Địa hình: <color=green>{terrainName}</color>)");
            }
            else
            {
                // Backup: Nếu quên gán Prefab thì vẫn đẻ cục Cylinder như cũ để khỏi hỏng game
                unitObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                unitObj.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
                unitObj.name = (factionId == 0 ? "Player " : "AI ") + type.ToString() + " (Dummy)";
                unitObj.GetComponent<Renderer>().material.color = color;
            }

            // Nếu Prefab chưa có sẵn script CivUnit thì add vào
            var civUnit = unitObj.GetComponent<CivUnit>();
            if (civUnit == null) civUnit = unitObj.AddComponent<CivUnit>();
            
            // Xử lý riêng độ cao lún đất cho khối Cylinder dự phòng
            if (prefabToSpawn == null) civUnit.yOffset = 0.5f;

            worldPos.y += civUnit.yOffset; // Nâng độ cao lúc sinh ra
            unitObj.transform.position = worldPos;

            civUnit.unitType = type;
            civUnit.factionId = factionId;
            civUnit.Init(map);
        }
    }
}
