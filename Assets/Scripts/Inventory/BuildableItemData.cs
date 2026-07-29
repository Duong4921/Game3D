using UnityEngine;

namespace MiniCiv
{
    public enum BuildableType { Building, MilitaryUnit, CivilianUnit }

    [CreateAssetMenu(fileName = "New Buildable Item", menuName = "MiniCiv/Buildable Item")]
    public class BuildableItemData : ScriptableObject
    {
        public string itemName;
        public Sprite icon;
        public int productionCost = 10;
        public BuildableType itemType;

        [Header("Dành riêng cho Lính")]
        public GameObject unitPrefab; // Chỉ dùng nếu itemType là Unit
    }
}
