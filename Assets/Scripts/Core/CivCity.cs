﻿﻿using UnityEngine;
using System.Collections.Generic;
using RedBjorn.ProtoTiles;

namespace MiniCiv
{
    public class CivCity : Fusion.NetworkBehaviour
    {
        [Fusion.Networked] public int factionId { get; set; } = 0; // 0: Player, 1: AI
        public int population = 1;
        public int cityRadius = 1;

        [Header("Tầm nhìn")]
        public int visionRange = 2;

        [Header("Kho Tài nguyên Thành phố")]
        public int foodStored = 0;
        public int prodStored = 0;
        public int goldPerTurn = 0;

        [Header("Sáº£n xuáº¥t")]
        public List<BuildableItemData> productionQueue = new List<BuildableItemData>();
        public int currentProductionProgress = 0;

        private MapEntity _map;
        private List<Vector3Int> _ownedTiles = new List<Vector3Int>();

        public override void Spawned()
        {
            _ownedTiles = new List<Vector3Int>();
        }

        public void Init(MapEntity map)
        {
            _map = map;
            ClaimTerritory();
            
            if (CivFogOfWarManager.Instance != null && _map != null && Object != null && HasStateAuthority)
            {
                var startTile = _map.Tile(transform.position);
                if (startTile != null)
                {
                    CivFogOfWarManager.Instance.UpdateVisionForUnit(new Vector3Int(-9999, -9999, -9999), startTile.Position, visionRange, factionId);
                }
            }
        }

        // Xin Ä‘áº¥t cáº¯m dÃ¹i (Má»Ÿ rá»™ng lÃ£nh thá»• theo bÃ¡n kÃ­nh)
        private void ClaimTerritory()
        {
            if (_map == null || CivTileManager.Instance == null) return;
            
            // Láº¥y tá»a Ä‘á»™ Ã´ trung tÃ¢m
            var centerTile = _map.Tile(transform.position);
            if (centerTile == null) return;

            Vector3Int centerTilePos = centerTile.Position;
            var tilesInRange = _map.Area(centerTilePos, cityRadius);

            foreach (var pos in tilesInRange)
            {
                var civTile = CivTileManager.Instance.GetCivTile(pos);
                if (civTile != null && civTile.ownerFactionId == -1) // Ã” Ä‘áº¥t cÃ²n vÃ´ chá»§
                {
                    _ownedTiles.Add(pos);
                    
                    // Nhuá»™m mÃ u lÃ£nh thá»• (Xanh biá»ƒn cho Player, Äá» cho mÃ¡y)
                    Color borderC = (Object != null && HasStateAuthority) ? Color.blue : Color.red;
                    CivTileManager.Instance.SetTileOwner(pos, factionId, borderC);
                }
            }
        }

        // Káº¿ toÃ¡n trÆ°á»Ÿng Ä‘i thu thuáº¿ (ÄÆ°á»£c gá»i tá»± Ä‘á»™ng má»—i khi Next Turn)
        public void CollectYields()
        {
            int totalFood = 0;
            int totalProd = 0;
            int totalGold = 0;

            // QuÃ©t qua toÃ n bá»™ Ä‘áº¥t mÃ¬nh sá»Ÿ há»¯u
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

            // Gá»­i vào kho thÃ nh phá»‘
            foodStored += totalFood;
            prodStored += totalProd;
            goldPerTurn = totalGold;

            // Chuyá»ƒn vÃ ng vào ngÃ¢n khá»‘ tá»•ng của quá»‘c gia Player
            if (HasStateAuthority)
            {
                CivGameManager.Instance.playerGold += goldPerTurn;
            }
            
            Debug.Log($"<color=yellow>Thành phá»‘ {name} thu hoáº¡ch: +{totalFood} Food, +{totalProd} Prod, +{totalGold} Gold</color>");
        }

        public void ProcessProduction()
        {
            if (productionQueue.Count == 0)
            {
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

            Debug.Log($"<color=cyan>[Sáº£n xuáº¥t]</color> Thành phá»‘ {name} Ä‘ang Ä‘Ãºc {currentItem.itemName}: Tiáº¿n Ä‘á»™ {currentProductionProgress}/{currentItem.productionCost} (ÄÃ£ náº¡p {prodPerTurn} BÃºa turn nÃ y)");

            if (currentProductionProgress >= currentItem.productionCost)
            {
                Debug.Log($"<color=green>[Sáº£n xuáº¥t]</color> Thành phá»‘ {name} đã náº¡p Ä‘á»§ BÃºa ({currentProductionProgress}/{currentItem.productionCost}) Ä‘á»ƒ hoÃ n thÃ nh {currentItem.itemName}!");
                CompleteProduction(currentItem);
                productionQueue.RemoveAt(0);
                currentProductionProgress = 0;
            }
            else
            {
                int remainingTurns = Mathf.CeilToInt((float)(currentItem.productionCost - currentProductionProgress) / prodPerTurn);
                Debug.Log($"<color=cyan>[Sáº£n xuáº¥t]</color> {currentItem.itemName} cáº§n thÃªm khoáº£ng {remainingTurns} lÆ°á»£t ná»¯a.");
            }
        }

        public void CompleteProduction(BuildableItemData item)
        {
            Debug.Log($"<color=orange>[Thành phá»‘]</color> Báº¯t đầu quy trÃ¬nh bÃ n giao: {item.itemName} (Loáº¡i: {item.itemType})");
            if (item.itemType == BuildableType.Building)
            {
                Debug.Log($"<color=green>[Thành phá»‘]</color> ÄÃ£ xÃ¢y xong công trÃ¬nh: {item.itemName}");
            }
            else if (item.itemType == BuildableType.MilitaryUnit || item.itemType == BuildableType.CivilianUnit)
            {
                SpawnUnit(item.unitPrefab);
            }
        }

        private void SpawnUnit(GameObject unitPrefab)
        {
            Debug.Log($"<color=orange>[Äáº» LÃ­nh]</color> Äang khởi táº¡o thuáº­t toÃ¡n Ä‘áº» lÃ­nh cho Prefab: {(unitPrefab != null ? unitPrefab.name : "NULL")}");
            if (unitPrefab == null) 
            {
                Debug.LogError("<color=red>[Lá»—i Äáº» LÃ­nh]</color> KhÃ´ng cÃ³ UnitPrefab Ä‘Æ°á»£c gÃ¡n trong BuildableItemData! (HÃ£y check láº¡i file Asset trong Resources)");
                return;
            }
            
            var centerTile = _map.Tile(transform.position);
            if (centerTile == null) 
            {
                Debug.LogError("<color=red>[Lá»—i Äáº» LÃ­nh]</color> Thành phá»‘ khÃ´ng cÃ³ tá»a Ä‘á»™ trÃªn map!");
                return;
            }

            Debug.Log($"<color=orange>[Äáº» LÃ­nh]</color> Báº¯t đầu quÃ©t BFS xung quanh Thành phá»‘ (Tá»a Ä‘á»™ gá»‘c: {centerTile.Position})...");
            var spawnTilePos = FindNearestValidSpawnTile(centerTile.Position);
            
            if (spawnTilePos != new Vector3Int(-9999, -9999, -9999))
            {
                Vector3 worldPos = _map.WorldPosition(spawnTilePos);
                if (HasStateAuthority)
                {
                    GameObject newUnitGO = Runner.Spawn(unitPrefab, worldPos, Quaternion.identity, Object.InputAuthority, (runner, no) => {
                        CivUnit newUnitComp = no.GetComponent<CivUnit>();
                        if (newUnitComp != null)
                        {
                            newUnitComp.factionId = this.factionId;
                        }
                    }).gameObject;
                    
                    CivUnit newUnit = newUnitGO.GetComponent<CivUnit>();
                    if (newUnit != null)
                    {
                        newUnit.Init(_map);
                    }
                }
                Debug.Log($"<color=green>[Äáº» LÃ­nh Tá»‘t]</color> ÄÃ£ Ä‘áº» thÃ nh công {unitPrefab.name} tại tá»a Ä‘á»™ Hex: {spawnTilePos}");
            }
            else
            {
                Debug.LogWarning("<color=red>[Lá»—i Äáº» LÃ­nh]</color> BFS khÃ´ng tÃ¬m tháº¥y Ã´ trá»‘ng nÃ o xung quanh Thành phá»‘! (CÃ³ thá»ƒ bá»‹ vÃ¢y kÃ­n bá»Ÿi nÃºi/nÆ°á»›c/lÃ­nh khÃ¡c)");
            }
        }

        private Vector3Int FindNearestValidSpawnTile(Vector3Int startPos)
        {
            Queue<Vector3Int> frontier = new Queue<Vector3Int>();
            HashSet<Vector3Int> visited = new HashSet<Vector3Int>();

            frontier.Enqueue(startPos);
            visited.Add(startPos);

            // Thu tháº­p lÃ­nh hiá»‡n cÃ³ trÃªn map
            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            HashSet<Vector3Int> occupiedTiles = new HashSet<Vector3Int>();
            foreach (var u in allUnits)
            {
                var t = _map.Tile(u.transform.position);
                if (t != null) occupiedTiles.Add(t.Position);
            }

            // Ã‰p thuáº­t toÃ¡n hiá»ƒu ráº±ng Ã´ của Thành Phá»‘ (startPos) lÃ  Ã´ ÄÃƒ Bá»Š CHIáº¾M
            // Äá»ƒ lÃ­nh má»›i Ä‘áº» ra luÃ´n pháº£i bÆ°á»›c ra ngoÃ i 1 Ã´
            occupiedTiles.Add(startPos);

            while (frontier.Count > 0)
            {
                Vector3Int currentPos = frontier.Dequeue();
                var civTile = CivTileManager.Instance.GetCivTile(currentPos);
                
                if (civTile != null)
                {
                    // Trá»‘ng vÃ  Ä‘i Ä‘Æ°á»£c
                    if (civTile.terrainData.isWalkable && !occupiedTiles.Contains(currentPos))
                    {
                        return currentPos;
                    }

                    // Duyá»‡t lÃ¡ng giá»ng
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
