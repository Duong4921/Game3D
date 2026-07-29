using UnityEngine;
using System.Collections.Generic;

namespace MiniCiv
{
    [CreateAssetMenu(fileName = "NewBiomeTheme", menuName = "MiniCiv/Biome Theme")]
    public class CivBiomeTheme : ScriptableObject
    {
        [Header("Danh sách Prefab theo loại đất")]
        public List<GameObject> waterPrefabs = new List<GameObject>();
        public List<GameObject> grassPrefabs = new List<GameObject>();
        public List<GameObject> forestPrefabs = new List<GameObject>();
        public List<GameObject> mountainPrefabs = new List<GameObject>();
        public List<GameObject> sandPrefabs = new List<GameObject>();
        public List<GameObject> dirtPrefabs = new List<GameObject>();

        /// <summary>
        /// Bốc ngẫu nhiên một mô hình 3D trong danh sách dựa theo loại đất.
        /// variationSeed: Sử dụng tọa độ Perlin Noise để các khối cùng kiểu (ví dụ đồi) đứng cạnh nhau.
        /// </summary>
        public GameObject GetPrefab(TerrainType type, float variationSeed = -1f)
        {
            List<GameObject> targetList = GetListByType(type);
            
            if (targetList == null || targetList.Count == 0) return null;

            if (variationSeed < 0)
            {
                // Ngẫu nhiên hoàn toàn
                return targetList[Random.Range(0, targetList.Count)];
            }
            else
            {
                // Nội suy theo giá trị nhiễu (Ví dụ seed = 0.5f sẽ luôn chọn phần tử ở giữa danh sách)
                int index = Mathf.FloorToInt(variationSeed * targetList.Count);
                index = Mathf.Clamp(index, 0, targetList.Count - 1);
                return targetList[index];
            }
        }

        private List<GameObject> GetListByType(TerrainType type)
        {
            switch (type)
            {
                case TerrainType.Water: return waterPrefabs;
                case TerrainType.Grassland: return grassPrefabs;
                case TerrainType.Forest: return forestPrefabs;
                case TerrainType.Mountain: return mountainPrefabs;
                case TerrainType.Sand: return sandPrefabs;
                case TerrainType.Dirt: return dirtPrefabs;
                default: return grassPrefabs;
            }
        }
    }
}
