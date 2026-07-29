using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace MiniCiv
{
    public class CivAIController : MonoBehaviour
    {
        public static CivAIController Instance;
        public int aiFactionId = 1;

        void Awake()
        {
            Instance = this;
        }

        // Được GameManager gọi khi tới lượt AI
        public void PlayTurn()
        {
            StartCoroutine(AILoop());
        }

        private IEnumerator AILoop()
        {
            // Nghỉ 1 nhịp cho giống người thật
            yield return new WaitForSeconds(0.5f);

            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            List<CivUnit> myUnits = new List<CivUnit>();
            
            // Tìm toàn bộ lính phe đỏ (Máy)
            foreach (var u in allUnits)
            {
                if (u.factionId == aiFactionId) myUnits.Add(u);
            }

            var map = CivGameManager.Instance.mapEntity;

            foreach (var unit in myUnits)
            {
                if (unit == null || map == null) continue;

                var tile = map.Tile(unit.transform.position);
                if (tile == null) continue;

                // 1. Quét tìm những ô đất có thể bước tới (trong phạm vi Movement Points)
                var area = map.Area(tile.Position, unit.currentMP);
                if (area.Count > 1)
                {
                    // Lựa ngẫu nhiên 1 ô để hành quân
                    var randomDest = area[Random.Range(1, area.Count)];
                    unit.MoveTo(randomDest);
                    
                    // Chờ nó chạy bộ tới đích
                    yield return new WaitForSeconds(1.0f);
                }

                // 2. Nếu là xe bò Settler thì có tỷ lệ cắm cọc xây thành phố luôn
                if (unit.unitType == UnitType.Settler && Random.value > 0.5f)
                {
                    yield return new WaitForSeconds(0.3f);
                    
                    // (Lấy tạm khối cầu Sphere màu đỏ làm Model Thành phố AI cho lẹ)
                    GameObject tempCityModel = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    tempCityModel.GetComponent<Renderer>().material.color = Color.red;
                    tempCityModel.transform.localScale = Vector3.one * 0.7f;
                    
                    unit.FoundCity(tempCityModel);
                }
            }

            yield return new WaitForSeconds(0.5f);
            
            // Chơi xong, ném trả lượt lại cho Player
            CivGameManager.Instance.EndAITurn();
        }
    }
}
