using UnityEngine;
using System.Collections.Generic;
using RedBjorn.ProtoTiles;

namespace MiniCiv
{
    public class CivCity : MonoBehaviour
    {
        public int factionId = 0; // 0: Player, 1: AI
        public int population = 1;
        public int cityRadius = 1;

        [Header("Tầm nhìn")]
        public int visionRange = 2;

        [Header("Kho Tài nguyên Thành phố")]
        public int foodStored = 0;
        public int prodStored = 0;
        public int goldPerTurn = 0;

        [Header("Sản xuất")]
        public List<BuildableItemData> productionQueue = new List<BuildableItemData>();
        public int currentProductionProgress = 0;

        private MapEntity _map;
        private List<Vector3Int> _ownedTiles = new List<Vector3Int>();

        public void Init(MapEntity map)
        {
            _map = map;
            ClaimTerritory();
            
            if (CivFogOfWarManager.Instance != null && _map != null && factionId == 0)
            {
                var startTile = _map.Tile(transform.position);
                if (startTile != null)
                {
                    CivFogOfWarManager.Instance.UpdateVisionForUnit(new Vector3Int(-9999, -9999, -9999), startTile.Position, visionRange, factionId);
                }
            }
        }

        // Xin đất cắm dùi (Mở rộng lãnh thổ theo bán kính)
        private void ClaimTerritory()
        {
            if (_map == null || CivTileManager.Instance == null) return;
            
            // Lấy tọa độ ô trung tâm
            var centerTile = _map.Tile(transform.position);
            if (centerTile == null) return;

            Vector3Int centerTilePos = centerTile.Position;
            var tilesInRange = _map.Area(centerTilePos, cityRadius);

            foreach (var pos in tilesInRange)
            {
                var civTile = CivTileManager.Instance.GetCivTile(pos);
                if (civTile != null && civTile.ownerFactionId == -1) // Ô đất còn vô chủ
                {
                    _ownedTiles.Add(pos);
                    
                    // Nhuộm màu lãnh thổ (Xanh biển cho Player, Đỏ cho máy)
                    Color borderC = factionId == 0 ? Color.blue : Color.red;
                    CivTileManager.Instance.SetTileOwner(pos, factionId, borderC);
                }
            }
        }

        // Kế toán trưởng đi thu thuế (Được gọi tự động mỗi khi Next Turn)
        public void CollectYields()
        {
            int totalFood = 0;
            int totalProd = 0;
            int totalGold = 0;

            // Quét qua toàn bộ đất mình sở hữu
            foreach (var pos in _ownedTiles)
            {
                var civTile = CivTileManager.Instance.GetCivTile(pos);
                if (civTile != null && civTile.terrainData != null)
                {
                    totalFood += civTile.terrainData.yields.Food;
                    totalProd += civTile.terrainData.yields.Production;
                    totalGold += civTile.terrainData.yields.Gold;
                }
            }

            // Gửi vào kho thành phố
            foodStored += totalFood;
            prodStored += totalProd;
            goldPerTurn = totalGold;

            // Chuyển vàng vào ngân khố tổng của quốc gia Player
            if (factionId == 0)
            {
                CivGameManager.Instance.playerGold += goldPerTurn;
            }
            
            Debug.Log($"<color=yellow>Thành phố {name} thu hoạch: +{totalFood} Food, +{totalProd} Prod, +{totalGold} Gold</color>");
        }

        public void ProcessProduction()
        {
            if (productionQueue.Count == 0)
            {
                // Tạm thời tắt log này vì nó sẽ chạy mỗi turn gây rác
                // Debug.Log($"<color=gray>[Sản xuất]</color> Thành phố {name} không có gì trong hàng đợi.");
                return;
            }

            int prodPerTurn = 0;
            foreach (var pos in _ownedTiles)
            {
                var civTile = CivTileManager.Instance.GetCivTile(pos);
                if (civTile != null && civTile.terrainData != null) prodPerTurn += civTile.terrainData.yields.Production;
            }

            if (prodPerTurn <= 0) prodPerTurn = 1;

            currentProductionProgress += prodPerTurn;
            BuildableItemData currentItem = productionQueue[0];

            Debug.Log($"<color=cyan>[Sản xuất]</color> Thành phố {name} đang đúc {currentItem.itemName}: Tiến độ {currentProductionProgress}/{currentItem.productionCost} (Đã nạp {prodPerTurn} Búa turn này)");

            if (currentProductionProgress >= currentItem.productionCost)
            {
                Debug.Log($"<color=green>[Sản xuất]</color> Thành phố {name} đã nạp đủ Búa ({currentProductionProgress}/{currentItem.productionCost}) để hoàn thành {currentItem.itemName}!");
                CompleteProduction(currentItem);
                productionQueue.RemoveAt(0);
                currentProductionProgress = 0;
            }
            else
            {
                int remainingTurns = Mathf.CeilToInt((float)(currentItem.productionCost - currentProductionProgress) / prodPerTurn);
                Debug.Log($"<color=cyan>[Sản xuất]</color> {currentItem.itemName} cần thêm khoảng {remainingTurns} lượt nữa.");
            }
        }

        public void CompleteProduction(BuildableItemData item)
        {
            Debug.Log($"<color=orange>[Thành phố]</color> Bắt đầu quy trình bàn giao: {item.itemName} (Loại: {item.itemType})");
            if (item.itemType == BuildableType.Building)
            {
                Debug.Log($"<color=green>[Thành phố]</color> Đã xây xong công trình: {item.itemName}");
            }
            else if (item.itemType == BuildableType.MilitaryUnit || item.itemType == BuildableType.CivilianUnit)
            {
                SpawnUnit(item.unitPrefab);
            }
        }

        private void SpawnUnit(GameObject unitPrefab)
        {
            Debug.Log($"<color=orange>[Đẻ Lính]</color> Đang khởi tạo thuật toán đẻ lính cho Prefab: {(unitPrefab != null ? unitPrefab.name : "NULL")}");
            if (unitPrefab == null) 
            {
                Debug.LogError("<color=red>[Lỗi Đẻ Lính]</color> Không có UnitPrefab được gán trong BuildableItemData! (Hãy check lại file Asset trong Resources)");
                return;
            }
            
            var centerTile = _map.Tile(transform.position);
            if (centerTile == null) 
            {
                Debug.LogError("<color=red>[Lỗi Đẻ Lính]</color> Thành phố không có tọa độ trên map!");
                return;
            }

            Debug.Log($"<color=orange>[Đẻ Lính]</color> Bắt đầu quét BFS xung quanh Thành phố (Tọa độ gốc: {centerTile.Position})...");
            var spawnTilePos = FindNearestValidSpawnTile(centerTile.Position);
            
            if (spawnTilePos != new Vector3Int(-9999, -9999, -9999))
            {
                Vector3 worldPos = _map.WorldPosition(spawnTilePos);
                GameObject newUnitGO = Instantiate(unitPrefab, worldPos, Quaternion.identity);
                CivUnit newUnit = newUnitGO.GetComponent<CivUnit>();
                if (newUnit != null)
                {
                    newUnit.factionId = this.factionId;
                    newUnit.Init(_map);
                }
                
                Debug.Log($"<color=green>[Đẻ Lính Tốt]</color> Đã đẻ thành công {unitPrefab.name} tại tọa độ Hex: {spawnTilePos}");
            }
            else
            {
                Debug.LogWarning("<color=red>[Lỗi Đẻ Lính]</color> BFS không tìm thấy ô trống nào xung quanh Thành phố! (Có thể bị vây kín bởi núi/nước/lính khác)");
            }
        }

        private Vector3Int FindNearestValidSpawnTile(Vector3Int startPos)
        {
            Queue<Vector3Int> frontier = new Queue<Vector3Int>();
            HashSet<Vector3Int> visited = new HashSet<Vector3Int>();

            frontier.Enqueue(startPos);
            visited.Add(startPos);

            // Thu thập lính hiện có trên map
            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            HashSet<Vector3Int> occupiedTiles = new HashSet<Vector3Int>();
            foreach (var u in allUnits)
            {
                var t = _map.Tile(u.transform.position);
                if (t != null) occupiedTiles.Add(t.Position);
            }

            // Ép thuật toán hiểu rằng ô của Thành Phố (startPos) là ô ĐÃ BỊ CHIẾM
            // Để lính mới đẻ ra luôn phải bước ra ngoài 1 ô
            occupiedTiles.Add(startPos);

            while (frontier.Count > 0)
            {
                Vector3Int currentPos = frontier.Dequeue();
                var civTile = CivTileManager.Instance.GetCivTile(currentPos);
                
                if (civTile != null)
                {
                    // Trống và đi được
                    if (civTile.terrainData.isWalkable && !occupiedTiles.Contains(currentPos))
                    {
                        return currentPos;
                    }

                    // Duyệt láng giềng
                    foreach (var dir in CivTileManager.hexDirections)
                    {
                        Vector3Int neighbor = currentPos + dir;
                        if (!visited.Contains(neighbor) && CivTileManager.Instance.GetCivTile(neighbor) != null)
                        {
                            frontier.Enqueue(neighbor);
                            visited.Add(neighbor);
                        }
                    }
                }
            }
            return new Vector3Int(-9999, -9999, -9999); 
        }
    }
}
