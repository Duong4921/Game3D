import re

with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs', 'r', encoding='utf-8') as f:
    code = f.read()

old_func = '''        public void FoundCity(GameObject cityPrefab)
        {
            if (unitType != UnitType.Settler) return;

            if (HasStateAuthority)
            {
                Vector3 spawnPos = transform.position;
                GameObject cityObj = Runner.Spawn(cityPrefab, spawnPos, Quaternion.identity, Object.InputAuthority).gameObject;
                
                CivCity city = cityObj.GetComponent<CivCity>();
                if (city != null && CivGameManager.Instance != null && CivGameManager.Instance.mapEntity != null)
                {
                    city.factionId = this.factionId;
                    city.Init(CivGameManager.Instance.mapEntity);
                }

                Debug.Log($"<color=cyan>[Đế chế]</color> {name} phe {factionId} vừa cắm cọc dựng thành phố mới!");
                Runner.Despawn(Object);
            }
            else
            {
                Rpc_RequestFoundCity();
            }
        }'''

new_func = '''        public void FoundCity(GameObject cityPrefab)
        {
            if (unitType != UnitType.Settler) return;

            if (HasStateAuthority)
            {
                Vector3 spawnPos = transform.position;
                GameObject cityObj = Runner.Spawn(cityPrefab, spawnPos, Quaternion.identity, Object.InputAuthority, (runner, no) => {
                    CivCity cityComp = no.GetComponent<CivCity>();
                    if (cityComp != null)
                    {
                        cityComp.factionId = this.factionId;
                    }
                }).gameObject;
                
                CivCity city = cityObj.GetComponent<CivCity>();
                if (city != null && CivGameManager.Instance != null && CivGameManager.Instance.mapEntity != null)
                {
                    city.Init(CivGameManager.Instance.mapEntity);
                }

                Debug.Log($"<color=cyan>[Đế chế]</color> {name} phe {factionId} vừa cắm cọc dựng thành phố mới!");
                Runner.Despawn(Object);
            }
            else
            {
                Rpc_RequestFoundCity();
            }
        }'''

code = code.replace(old_func, new_func)

with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs', 'w', encoding='utf-8') as f:
    f.write(code)

print('Replaced CivUnit successfully')


with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivCity.cs', 'r', encoding='utf-8') as f:
    code = f.read()

old_func2 = '''                if (spawnTilePos != new Vector3Int(-9999, -9999, -9999))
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
            }'''

new_func2 = '''                if (spawnTilePos != new Vector3Int(-9999, -9999, -9999))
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
                
                Debug.Log($"<color=green>[Đẻ Lính Tốt]</color> Đã đẻ thành công {unitPrefab.name} tại tọa độ Hex: {spawnTilePos}");
            }'''

code = code.replace(old_func2, new_func2)

with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivCity.cs', 'w', encoding='utf-8') as f:
    f.write(code)

print('Replaced CivCity successfully')
