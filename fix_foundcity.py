import re

with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs', 'r', encoding='utf-8') as f:
    code = f.read()

old_func = '''        public void FoundCity(GameObject cityPrefab)
        {
            if (unitType != UnitType.Settler) return;

            Vector3 spawnPos = transform.position;
            GameObject cityObj = Instantiate(cityPrefab, spawnPos, Quaternion.identity);
            
            CivCity city = cityObj.GetComponent<CivCity>();
            if (city != null && CivGameManager.Instance != null && CivGameManager.Instance.mapEntity != null)
            {
                city.factionId = this.factionId;
                city.Init(CivGameManager.Instance.mapEntity);
            }

            Debug.Log($"<color=cyan>[Đế chế]</color> {name} phe {factionId} vừa cắm cọc dựng thành phố mới!");
            Destroy(gameObject);
        }'''

new_func = '''        public void FoundCity(GameObject cityPrefab)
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
        }

        [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
        public void Rpc_RequestFoundCity()
        {
            if (CivGameManager.Instance != null && CivGameManager.Instance.cityPrefab != null)
            {
                FoundCity(CivGameManager.Instance.cityPrefab);
            }
        }'''

code = code.replace(old_func, new_func)

with open(r'D:\UnityProjects\MiniCiv\Assets\Scripts\Core\CivUnit.cs', 'w', encoding='utf-8') as f:
    f.write(code)

print('Replaced successfully')
