using UnityEngine;
using System.Collections.Generic;

namespace MiniCiv
{
    [CreateAssetMenu(fileName = "NewImprovementData", menuName = "MiniCiv/Improvement Data")]
    public class CivImprovementData : ScriptableObject
    {
        public string improvementName;
        
        [Header("Điều kiện xây dựng")]
        public List<TerrainType> validTerrains; // Chỉ được xây trên những loại đất này
        public int turnsToBuild = 3;            // Cần bao nhiêu lượt để hoàn thành
        
        [Header("Hiệu ứng khi xây xong")]
        public CivTileYield yieldBonus;         // Cộng thêm bao nhiêu Thực/Búa/Vàng
        
        [Header("Đồ họa & Animation")]
        public GameObject modelPrefab;          // Prefab 3D để vứt ra map khi xây xong
        public string workAnimationTrigger = "Hammering"; // Tên Trigger Animation của Kevin Iglesias (Farming, Mining, Hammering)
    }
}
