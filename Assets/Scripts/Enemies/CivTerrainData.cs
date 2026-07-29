using UnityEngine;

namespace MiniCiv
{
    public enum FogState
    {
        Unexplored,
        Discovered,
        Visible
    }

    public enum TerrainType
    {
        Water,
        Grassland,
        Forest,
        Mountain,
        Sand,
        Dirt,
        River,
        Path
    }

    [System.Serializable]
    public class CivTileYield
    {
        public int Food;
        public int Production;
        public int Gold;
    }

    [CreateAssetMenu(fileName = "NewTerrainData", menuName = "MiniCiv/Terrain Data")]
    public class CivTerrainData : ScriptableObject
    {
        public TerrainType terrainType;
        public bool isWalkable = true;
        public int movementCost = 1;
        
        [Header("Trạng thái Xây dựng")]
        public CivImprovementData CurrentImprovement;
        public bool IsBeingWorked = false; // Đánh dấu ô đất đang có thợ cắm chốt
        
        // Reset state mỗi khi chạy game để tránh lưu vào file .asset
        private void OnEnable()
        {
            IsBeingWorked = false;
            CurrentImprovement = null;
        }
        
        [Header("Tài nguyên sinh ra mỗi lượt")]
        public CivTileYield yields;

        [Header("Màu sắc hiển thị (Test Graphic)")]
        public Color defaultColor = Color.white;
    }
}
