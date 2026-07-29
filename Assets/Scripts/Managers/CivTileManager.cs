using System.Collections.Generic;
using UnityEngine;
using RedBjorn.ProtoTiles;

namespace MiniCiv
{
    // Lớp chứa dữ liệu mở rộng cho một ô lục giác (Hex Tile) trong game Civ
    public class CivTile
    {
        public TileEntity hexTile;
        public CivTerrainData terrainData;
        public int ownerFactionId = -1; // -1: chưa ai chiếm, 0: Player, 1: AI
        public GameObject visualObject; // Cục 3D hiển thị trên Scene
        public GameObject ghostLeftObj; // Bản sao ảo ảnh Cực Tây
        public GameObject ghostRightObj; // Bản sao ảo ảnh Cực Đông

        [Header("Fog of War")]
        public FogState playerFogState = FogState.Unexplored;
        public int sightCount = 0;
        public MeshRenderer fogRenderer;
        public MeshRenderer fogGhostLeftRenderer;
        public MeshRenderer fogGhostRightRenderer;
    }

    public class CivTileManager : MonoBehaviour
    {
        public static CivTileManager Instance;
        
        // Từ điển ánh xạ từ Tọa độ lưới (Vector3Int) sang dữ liệu CivTile
        private Dictionary<Vector3Int, CivTile> _gridData = new Dictionary<Vector3Int, CivTile>();

        void Awake()
        {
            Instance = this;
        }

        public void RegisterTile(TileEntity tile, CivTerrainData data, GameObject visualObj)
        {
            if (!_gridData.ContainsKey(tile.Position))
            {
                CivTile newTile = new CivTile() { 
                    hexTile = tile, 
                    terrainData = data,
                    visualObject = visualObj
                };
                
                if (CivFogOfWarManager.Instance != null && visualObj != null)
                {
                    newTile.fogRenderer = CivFogOfWarManager.Instance.AddFogToTile(visualObj);
                }
                else
                {
                    if (CivFogOfWarManager.Instance == null) Debug.LogWarning("<color=red>[CivTileManager]</color> CivFogOfWarManager.Instance IS NULL khi gọi RegisterTile!");
                }

                _gridData.Add(tile.Position, newTile);
            }
        }

        public CivTile GetCivTile(Vector3Int position)
        {
            if (_gridData.TryGetValue(position, out CivTile civTile))
                return civTile;
            return null;
        }

        // Đổi màu ô đất để thể hiện lãnh thổ
        public void SetTileOwner(Vector3Int position, int factionId, Color borderC)
        {
            var tile = GetCivTile(position);
            if (tile != null)
            {
                tile.ownerFactionId = factionId;
                
                // Hiệu ứng đổi màu lãnh thổ (Tạm thời tô màu đè lên)
                Color mixedColor = Color.Lerp(tile.terrainData.defaultColor, borderC, 0.4f);

                if (tile.visualObject != null)
                {
                    Renderer rend = tile.visualObject.GetComponentInChildren<Renderer>();
                    if (rend != null) rend.material.color = mixedColor;
                }
                if (tile.ghostLeftObj != null)
                {
                    Renderer rend = tile.ghostLeftObj.GetComponentInChildren<Renderer>();
                    if (rend != null) rend.material.color = mixedColor;
                }
                if (tile.ghostRightObj != null)
                {
                    Renderer rend = tile.ghostRightObj.GetComponentInChildren<Renderer>();
                    if (rend != null) rend.material.color = mixedColor;
                }
            }
        }

        // --- THUẬT TOÁN TÌM ĐƯỜNG A* CHO HEX GRID CUBE COORDINATES ---
        public static Vector3Int[] hexDirections = new Vector3Int[]
        {
            new Vector3Int(1, -1, 0), new Vector3Int(1, 0, -1), new Vector3Int(0, 1, -1),
            new Vector3Int(-1, 1, 0), new Vector3Int(-1, 0, 1), new Vector3Int(0, -1, 1)
        };

        public List<Vector3Int> FindPath(Vector3Int start, Vector3Int target)
        {
            if (!_gridData.ContainsKey(start) || !_gridData.ContainsKey(target)) return null;

            var openSet = new List<Vector3Int> { start };
            var cameFrom = new Dictionary<Vector3Int, Vector3Int>();
            
            var gScore = new Dictionary<Vector3Int, int>();
            foreach (var pos in _gridData.Keys) gScore[pos] = 999999;
            gScore[start] = 0;

            var fScore = new Dictionary<Vector3Int, int>();
            foreach (var pos in _gridData.Keys) fScore[pos] = 999999;
            fScore[start] = Distance(start, target);

            int safeguard = 0;
            while (openSet.Count > 0 && safeguard < 5000)
            {
                safeguard++;
                Vector3Int current = openSet[0];
                for (int i = 1; i < openSet.Count; i++)
                {
                    if (fScore[openSet[i]] < fScore[current]) current = openSet[i];
                }

                if (current == target) return ReconstructPath(cameFrom, current);

                openSet.Remove(current);

                foreach (var dir in hexDirections)
                {
                    Vector3Int neighbor = current + dir;
                    
                    // Hack Bản Đồ Địa Cầu: Nếu đi ra ngoài lưới ở trục X, tìm ô đối diện
                    if (!_gridData.ContainsKey(neighbor))
                    {
                        if (dir.x > 0) neighbor = FindOppositeWrapTile(current, true);
                        else if (dir.x < 0) neighbor = FindOppositeWrapTile(current, false);
                    }

                    if (!_gridData.ContainsKey(neighbor)) continue;

                    var civTile = _gridData[neighbor];
                    // Nếu gặp núi hoặc nước (không đi được), bỏ qua
                    if (!civTile.terrainData.isWalkable) continue;

                    int cost = civTile.terrainData.movementCost;
                    int tentative_gScore = gScore[current] + cost;

                    if (tentative_gScore < gScore[neighbor])
                    {
                        cameFrom[neighbor] = current;
                        gScore[neighbor] = tentative_gScore;
                        fScore[neighbor] = tentative_gScore + Distance(neighbor, target);
                        if (!openSet.Contains(neighbor)) openSet.Add(neighbor);
                    }
                }
            }
            return null;
        }

        public int Distance(Vector3Int a, Vector3Int b)
        {
            int normalDist = (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) + Mathf.Abs(a.z - b.z)) / 2;
            CivMapGenerator gen = FindFirstObjectByType<CivMapGenerator>();
            int mapRad = gen != null ? gen.mapRadius : 50;

            if (Mathf.Abs(a.x - b.x) > mapRad)
            {
                return normalDist / 3; // Ép A* ưu tiên tìm đường băng qua Rìa Bản Đồ
            }
            return normalDist;
        }

        private Vector3Int FindOppositeWrapTile(Vector3Int currentPos, bool goingEast)
        {
            var map = CivGameManager.Instance.mapEntity;
            if (map == null) return currentPos;

            Vector3 worldPos = map.WorldPosition(map.Tile(currentPos));
            Vector3Int bestTile = currentPos;
            float bestDist = 99999f;
            float targetZ = worldPos.z;

            CivMapGenerator gen = FindFirstObjectByType<CivMapGenerator>();
            int mapRad = gen != null ? gen.mapRadius : 50;

            foreach (var pos in _gridData.Keys)
            {
                // Đi sang Đông thì tìm ô xa nhất bên Tây (x cực âm)
                if (goingEast && pos.x > -mapRad * 0.8f) continue;
                // Đi sang Tây thì tìm ô xa nhất bên Đông (x cực dương)
                if (!goingEast && pos.x < mapRad * 0.8f) continue;

                var checkTile = map.Tile(pos);
                if (checkTile == null) continue;

                Vector3 checkWorld = map.WorldPosition(checkTile);
                float distZ = Mathf.Abs(checkWorld.z - targetZ); // Khớp vĩ độ Z

                if (distZ < bestDist)
                {
                    bestDist = distZ;
                    bestTile = pos;
                }
            }
            return bestTile;
        }

        private List<Vector3Int> ReconstructPath(Dictionary<Vector3Int, Vector3Int> cameFrom, Vector3Int current)
        {
            var path = new List<Vector3Int>();
            while (cameFrom.ContainsKey(current))
            {
                path.Add(current);
                current = cameFrom[current];
            }
            path.Reverse();
            return path;
        }
    }
}
