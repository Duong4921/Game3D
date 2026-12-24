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

        // ÄÆ°á»£c GameManager gá»i khi tá»›i lÆ°á»£t AI
        public void PlayTurn()
        {
            StartCoroutine(AILoop());
        }

        private IEnumerator AILoop()
        {
            // Nghá»‰ 1 nhá»‹p cho giá»‘ng ngÆ°á»i tháº­t
            yield return new WaitForSeconds(0.5f);

            var allUnits = FindObjectsByType<CivUnit>(FindObjectsSortMode.None);
            List<CivUnit> myUnits = new List<CivUnit>();
            
            // TÃ¬m toÃ n bá»™ lÃ­nh phe Ä‘á» (MÃ¡y)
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

                // 1. QuÃ©t tÃ¬m nhá»¯ng Ã´ Ä‘áº¥t cÃ³ thá»ƒ bÆ°á»›c tá»›i (trong pháº¡m vi Movement Points)
                var area = map.Area(tile.Position, unit.currentMP);
                if (area.Count > 1)
                {
                    // Lá»±a ngáº«u nhiÃªn 1 Ã´ Ä‘á»ƒ hÃ nh quÃ¢n
                    var randomDest = area[Random.Range(1, area.Count)];
                    unit.MoveTo(randomDest);
                    
                    // Chá» nÃ³ cháº¡y bá»™ tá»›i Ä‘Ã­ch
                    yield return new WaitForSeconds(1.0f);
                }

                // 2. Náº¿u lÃ  xe bÃ² Settler thÃ¬ cÃ³ tá»· lá»‡ cáº¯m cá» c xÃ¢y thÃ nh phá»‘ luÃ´n
                if (unit.unitType == UnitType.Settler && Random.value > 0.5f)
                {
                    yield return new WaitForSeconds(0.3f);
                    
                    if (CivGameManager.Instance != null && CivGameManager.Instance.cityPrefab != null)
                    {
                        unit.FoundCity(CivGameManager.Instance.cityPrefab);
                    }
                }
            }

            yield return new WaitForSeconds(0.5f);
            
            // ChÆ¡i xong, nÃ©m tráº£ lÆ°á»£t láº¡i cho Player
            CivGameManager.Instance.EndAITurn();
        }
    }
}

