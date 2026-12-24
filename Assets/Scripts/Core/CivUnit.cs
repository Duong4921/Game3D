using UnityEngine;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using RedBjorn.ProtoTiles;

namespace MiniCiv
{
    public enum UnitType { Warrior, Settler, Worker }
    public enum WorkerState { Idle, Moving, Working }

    public class CivUnit : NetworkBehaviour
    {
        public UnitType unitType;
        [Networked] public int factionId { get; set; } // 0 = Player, 1 = AI

        [Header("Tầm nhìn")]
        public int visionRange = 2;

        [Header("Chỉ số cơ bản")]
        public int maxHP = 100;
        [Networked] public int currentHP { get; set; }
        public int combatStrength = 20;
        public int maxMovementPoints = 10; // Tạm thời đẩy lên 10 MP để lính chạy bao sân
        [Networked] public int currentMP { get; set; }
        [Networked] public NetworkBool net_IsWalking { get; set; }
        [Networked] public int net_DieTrigger { get; set; }
        [Networked] public int killCount { get; set; }
        
        // --- Sửa lỗi máu không trừ khi đánh nhau (Fusion 2) ---
        [Networked] public int pendingDamage { get; set; }
        [Networked] public PlayerRef lastAttacker { get; set; }

        private ChangeDetector _changeDetector;

        [Header("Worker Logic (Thợ xây)")]
        public WorkerState workerState = WorkerState.Idle;
        public Vector3Int targetTile;
        public CivImprovementData currentProject;
        public int turnsRemaining = 0;

        [Header("Đồ họa & Animation")]
        public Transform rotationNode; 
        public float moveSpeed = 5f;
        public float yOffset = 0.35f; // Nâng lính lên khỏi mặt đất để tránh bị lún
        
        public Animator anim;
        public string walkBoolParam = "IsWalking";
        public string attackTriggerParam = "Attack";
        public string hitTriggerParam = "Hit";
        public string dieTriggerParam = "Die";

        [Header("Thủy chiến")]
        public GameObject boatPrefab; // Tàu để đi trên nước

        private MapEntity _map;
        private Coroutine _movingCoroutine;
        
        private Renderer[] _modelRenderers;
        private GameObject _spawnedBoat;


        private bool _initialFogOpened = false;

        private void TryOpenInitialFog()
        {
            if (!_initialFogOpened && CivFogOfWarManager.Instance != null && _map != null && factionId == (MiniCiv_NetworkManager.Instance != null && MiniCiv_NetworkManager.Instance.Runner != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0))
            {
                _initialFogOpened = true;
                var startTile = _map.Tile(transform.position);
                if (startTile != null)
                {
                    CivFogOfWarManager.Instance.UpdateVisionForUnit(new Vector3Int(-9999, -9999, -9999), startTile.Position, visionRange, factionId);
                }
            }
        }

        public override void Spawned()
        {
            _changeDetector = GetChangeDetector(ChangeDetector.Source.SimulationState);

            if (CivGameManager.Instance != null && CivGameManager.Instance.mapEntity != null)
            {
                Init(CivGameManager.Instance.mapEntity);
            }

            if (HasStateAuthority)
            {
                currentHP = maxHP;
                currentMP = maxMovementPoints;
                pendingDamage = 0;
            }
            TryOpenInitialFog();
            SetupFactionIndicator();
        }

        public override void FixedUpdateNetwork()
        {
            // Fusion 2: Mọi thay đổi State của Networked Properties (trừ máu) phải diễn ra trong FixedUpdateNetwork
            if (pendingDamage > 0 && HasStateAuthority)
            {
                currentHP -= pendingDamage;
                Debug.Log($"[CombatTrace] {name} applied {pendingDamage} damage in FixedUpdateNetwork! new HP={currentHP}");
                
                if (currentHP <= 0) 
                {
                    Rpc_ConfirmKill(lastAttacker);
                }
                
                // Lab 8: Lưu sát thương gây ra lên Leaderboard
                Rpc_ConfirmDamage(pendingDamage, lastAttacker);
                
                Rpc_PlayHitVisuals();
                pendingDamage = 0; // Đã xử lý xong sát thương
            }
        }

        private void UpdateFactionIndicatorColor()
        {
            Transform indicator = transform.Find("FactionIndicator");
            if (indicator != null)
            {
                LineRenderer lr = indicator.GetComponent<LineRenderer>();
                if (lr != null)
                {
                    Color color = (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) ? new Color(0f, 1f, 0.2f, 1f) : new Color(1f, 0.15f, 0f, 1f);
                    lr.startColor = color;
                    lr.endColor = color;
                }
            }
        }

        private void SetupFactionIndicator()
        {
            GameObject baseRing = new GameObject("FactionIndicator");
            baseRing.transform.SetParent(this.transform);
            baseRing.transform.localPosition = Vector3.zero;
            
            LineRenderer lr = baseRing.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.startWidth = 0.08f;
            lr.endWidth = 0.08f;
            lr.loop = true;
            
            Shader spriteShader = Shader.Find("Sprites/Default");
            if (spriteShader != null) lr.material = new Material(spriteShader);
            
            Color color = (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) ? new Color(0f, 1f, 0.2f, 1f) : new Color(1f, 0.15f, 0f, 1f);
            lr.startColor = color;
            lr.endColor = color;

            baseRing.AddComponent<MiniCiv.Visuals.MiniCiv_FactionIndicator>();

            int segments = 36;
            lr.positionCount = segments;
            float radius = 0.65f;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * 3.14159f * 2 / segments;
                lr.SetPosition(i, new Vector3((float)System.Math.Cos(angle) * radius, 0, (float)System.Math.Sin(angle) * radius));
            }
        }

        public override void Render()
        {
            foreach (var change in _changeDetector.DetectChanges(this))
            {
                switch (change)
                {
                    case nameof(currentHP):
                    case nameof(currentMP):
                        var playerController = FindFirstObjectByType<CivPlayerController>();
                        if (playerController != null && playerController.selectedUnit == this)
                        {
                            if (CivUIManagerV2.Instance != null) CivUIManagerV2.Instance.ShowUnitInfo(this);
                        }
                        break;
                    case nameof(factionId):
                        UpdateFactionIndicatorColor();
                        TryOpenInitialFog();
                        var pc = FindFirstObjectByType<CivPlayerController>();
                        if (pc != null && pc.selectedUnit == this)
                        {
                            if (CivUIManagerV2.Instance != null) CivUIManagerV2.Instance.ShowUnitInfo(this);
                        }
                        break;
                    case nameof(net_IsWalking):
                        SafeSetAnimBool(walkBoolParam, net_IsWalking);
                        break;
                    case nameof(net_DieTrigger):
                        SafeSetAnimTrigger(dieTriggerParam);
                        break;
                }
            }
        }

        private bool _isInitialized = false;

        public void Init(MapEntity map)
        {
            if (_isInitialized) return;
            _isInitialized = true;

            _map = map;
            TryOpenInitialFog();
            UpdateFactionIndicatorColor();
            
            if (HasStateAuthority)
            {
                currentHP = maxHP;
                currentMP = maxMovementPoints;
            }
            
            // Fix lỗi kẹt Rừng: Tắt tương tác vật lý nhưng vẫn giữ Collider để click chuột
            var rbs = GetComponentsInChildren<Rigidbody>();
            foreach (var rb in rbs) rb.isKinematic = true;
            var cols = GetComponentsInChildren<Collider>();
            foreach (var col in cols) col.isTrigger = true;

            // Thu thập toàn bộ thân thể lính trước khi đẻ Thuyền ra
            _modelRenderers = GetComponentsInChildren<Renderer>();

            // Tự động tìm Animator nếu người dùng chưa gán
            if (anim == null) anim = GetComponentInChildren<Animator>();

            // Đúc sẵn Thuyền và giấu đi
            if (boatPrefab != null)
            {
                _spawnedBoat = Instantiate(boatPrefab, transform);
                _spawnedBoat.transform.localPosition = Vector3.zero;
                _spawnedBoat.SetActive(false);

                // Đổi màu Thuyền thành hơi đỏ nếu là phe Địch
                if (factionId == 1)
                {
                    var boatRenders = _spawnedBoat.GetComponentsInChildren<Renderer>();
                    foreach (var r in boatRenders) r.material.color = new Color(1f, 0.6f, 0.6f);
                }
            }

            if (CivFogOfWarManager.Instance != null && _map != null && factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0))
            {
                var startTile = _map.Tile(transform.position);
                if (startTile != null)
                {
                    CivFogOfWarManager.Instance.UpdateVisionForUnit(new Vector3Int(-9999, -9999, -9999), startTile.Position, visionRange, factionId);
                }
            }
        }

        public void ResetTurn()
        {
            currentMP = maxMovementPoints;
        }

        public void MoveTo(Vector3Int targetPos)
        {
            if (workerState == WorkerState.Working)
            {
                if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=orange>[Khóa Di Chuyển]</color> {name} đang dở tay xây dựng, không thể đi đâu! Vui lòng Hủy lệnh trước.");
                return;
            }

            if (currentMP <= 0)
            {
                if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=orange>[Di chuyển]</color> {name} đã hết sạch Điểm Di Chuyển (MP). Cần chờ tới Lượt tiếp theo!");
                return;
            }

            var startTile = _map.Tile(transform.position);
            if (startTile == null)
            {
                Debug.Log($"<color=red>[Lỗi Tọa Độ]</color> Hệ thống RedBjorn không tìm thấy ô lục giác nào ở ngay dưới chân {name} (Vị trí: {transform.position})! Cần kiểm tra lại vị trí spawn.");
                return;
            }

            var targetTile = _map.Tile(targetPos);
            if (targetTile == null)
            {
                Debug.Log($"<color=red>[Lỗi Tọa Độ]</color> Ô đích {targetPos} không nằm trong bản đồ lưới.");
                return;
            }

            if (startTile.Position == targetTile.Position) return; // Bấm tại chỗ

            // Dùng thuật toán A* nội bộ (CivTileManager) thay vì Pathfinder của RedBjorn
            var path = CivTileManager.Instance.FindPath(startTile.Position, targetTile.Position);
            
            if (path != null && path.Count > 0)
            {
                if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) 
                {
                    var startCivTile = CivTileManager.Instance.GetCivTile(startTile.Position);
                    var targetCivTile = CivTileManager.Instance.GetCivTile(targetPos);
                    
                    string startTerrain = startCivTile != null ? startCivTile.terrainData.terrainType.ToString() : "Vô định";
                    string targetTerrain = targetCivTile != null ? targetCivTile.terrainData.terrainType.ToString() : "Vô định";

                    Debug.Log($"<color=green>[Di chuyển Tốt]</color> {name} đi từ điểm có địa hình <color=cyan>[{startTerrain}]</color> tới điểm có địa hình <color=cyan>[{targetTerrain}]</color>. Số bước: {path.Count}");
                }
                if (_movingCoroutine != null) StopCoroutine(_movingCoroutine);
                _movingCoroutine = StartCoroutine(MovingSequence(path));
            }
            else
            {
                string terrainName = "Vô định";
                var targetCivTile = CivTileManager.Instance.GetCivTile(targetPos);
                if (targetCivTile != null && targetCivTile.terrainData != null)
                {
                    terrainName = targetCivTile.terrainData.terrainType.ToString();
                }
                
                if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=red>[Đường cụt]</color> {name} không thể vẽ đường tới {targetPos} (Địa hình đích: {terrainName}). Có thể do đứt gãy lưới RedBjorn hoặc thuật toán Pathfinder bị giới hạn!");
            }
        }

        private IEnumerator MovingSequence(List<Vector3Int> path)
        {
            int nextIndex = 0;
            
            // Kích hoạt Animation Đi bộ
            net_IsWalking = true;
            
            while (nextIndex < path.Count && currentMP > 0)
            {
                var targetPos = path[nextIndex];
                var civTile = CivTileManager.Instance.GetCivTile(targetPos);
                
                // --- ĐOẠN LOG CHẶN ĐOẠN LỖI ĐI XUYÊN NÚI ---
                if (civTile != null)
                {
                    if (!civTile.terrainData.isWalkable)
                    {
                        Debug.LogError($"<color=red>[LỖI NGHIÊM TRỌNG]</color> Lính {name} vừa dẫm lên ô {targetPos} ({civTile.terrainData.terrainType}). Ô này có isWalkable = FALSE! Nghĩa là thuật toán A* đã bị lủng và cấp phép đi xuyên tường!");
                    }
                    else if (civTile.terrainData.terrainType == TerrainType.Mountain)
                    {
                        Debug.LogWarning($"<color=yellow>[PHÁT HIỆN NGUYÊN NHÂN]</color> Lính {name} đi xuyên qua NÚI tại {targetPos}. File dữ liệu Mountain Data của bạn hiện đang được tích dấu 'Is Walkable = TRUE' ở ngoài Inspector. Hãy bỏ dấu tích đó đi!");
                    }
                }
                // ------------------------------------------

                int cost = civTile != null ? civTile.terrainData.movementCost : 1;
                
                if (currentMP < cost) 
                {
                    if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=yellow>[Kẹt]</color> {name} không đủ sức vào ô {targetPos}. Cần {cost} MP, nhưng chỉ còn {currentMP} MP.");
                    break; 
                }

                currentMP -= cost;
                if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=white>[Bước đi]</color> {name} đã bước vào ô {targetPos}. Trừ {cost} MP. MP còn lại: {currentMP}.");

                var tileEntity = _map.Tile(targetPos);
                if (tileEntity == null) break;

                Vector3 targetPoint = _map.WorldPosition(tileEntity);
                targetPoint.y += yOffset; // Căn chỉnh độ cao chân lính với mặt đất

                // Bản Đồ Địa Cầu: Nếu khoảng cách bước đi quá xa (Vượt rìa X), Dịch chuyển tức thời!
                if (Vector3.Distance(transform.position, targetPoint) > 20f)
                {
                    transform.position = targetPoint;
                    if (factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0)) Debug.Log($"<color=magenta>[Warp Portal]</color> {name} đã đi vòng qua Trái Đất!");
                }
                
                Vector3 stepDir = (targetPoint - transform.position).normalized;
                
                if (stepDir.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(stepDir, Vector3.up);
                    if (rotationNode != null) rotationNode.rotation = targetRot;
                    else transform.rotation = targetRot; // Tự xoay người nếu không có rotationNode

                    // Ép cả thuyền xoay theo hướng mặt
                    if (_spawnedBoat != null) _spawnedBoat.transform.rotation = targetRot;
                }

                // Xử lý xuống Nước (Thủy chiến)
                if (civTile != null && civTile.terrainData.terrainType == TerrainType.Water)
                {
                    SetEmbarkState(true);
                }
                else
                {
                    SetEmbarkState(false);
                }

                while (Vector3.Distance(transform.position, targetPoint) > 0.05f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPoint, moveSpeed * 3f * Time.deltaTime);
                    yield return null;
                }
                
                var oldPos = _map.Tile(transform.position).Position;
                transform.position = targetPoint;
                
                if (CivFogOfWarManager.Instance != null && factionId == (MiniCiv_NetworkManager.Instance != null ? MiniCiv_NetworkManager.Instance.Runner.LocalPlayer.PlayerId : 0))
                {
                    CivFogOfWarManager.Instance.UpdateVisionForUnit(oldPos, targetPos, visionRange, factionId);
                }
                else if (CivFogOfWarManager.Instance != null && factionId != 0)
                {
                    CivFogOfWarManager.Instance.UpdateEnemyVisibility();
                }

                nextIndex++;
            }
            _movingCoroutine = null;

            // Tắt Animation Đi bộ
            net_IsWalking = false;

            if (currentMP <= 0)
            {
                Debug.Log($"<color=gray>[Hết thể lực]</color> {name} đã cạn kiệt Movement Point.");
            }
        }

        public void FoundCity(GameObject cityPrefab)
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
        }

        [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
        public void Rpc_RequestFoundCity()
        {
            if (CivGameManager.Instance != null && CivGameManager.Instance.cityPrefab != null)
            {
                FoundCity(CivGameManager.Instance.cityPrefab);
            }
        }

        [Rpc(RpcSources.All, RpcTargets.All)]
        public void Rpc_BroadcastNextTurn(int turnFactionId)
        {
            if (CivGameManager.Instance != null)
            {
                CivGameManager.Instance.PlayerDeclaredReady(turnFactionId);
            }
        }

        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void Rpc_TakeDamage(int damage, PlayerRef attackerRef)
        {
            Debug.Log($"[CombatTrace] {name} Rpc_TakeDamage received! Damage={damage}, Old HP={currentHP}, Attacker={attackerRef}, HasStateAuthority={HasStateAuthority}");
            // Fusion 2: Không sửa máu trực tiếp ở đây, lưu vào buffer để xử lý trong FixedUpdateNetwork
            pendingDamage += damage;
            lastAttacker = attackerRef;
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void Rpc_ConfirmKill(PlayerRef attackerRef)
        {
            if (Runner.LocalPlayer == attackerRef)
            {
                killCount++;
                Debug.Log($"<color=yellow>[Điểm số]</color> {name} đã tiêu diệt kẻ địch! Tổng mạng: {killCount}");
            }
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void Rpc_ConfirmDamage(int damage, PlayerRef attackerRef)
        {
            // Nếu người ra đòn chính là máy của client này
            if (Runner.LocalPlayer == attackerRef)
            {
                // Lab 8: Cập nhật tổng sát thương lên PlayFab
                if (MiniCiv_PlayFabManager.Instance != null)
                {
                    MiniCiv_PlayFabManager.Instance.AddAndSaveDamage(damage);
                }
            }
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void Rpc_PlayHitVisuals()
        {
            if (CivVFXManager.Instance != null) CivVFXManager.Instance.PlayExplosion(transform.position);
            if (CivAudioManager.Instance != null) CivAudioManager.Instance.PlayExplosion();
            if (CivBlurManager.Instance != null) CivBlurManager.Instance.PlayHitBlur();

            if (currentHP <= 0)
            {
                SafeSetAnimTrigger(dieTriggerParam);
                net_DieTrigger++;
                if (Object != null) Runner.Despawn(Object); else Destroy(gameObject, 2f);
            }
            else
            {
                SafeSetAnimTrigger(hitTriggerParam);
            }
        }

        // Logic Lên thuyền / Xuống thuyền
        private void SetEmbarkState(bool isEmbarking)
        {
            if (_spawnedBoat == null) return; // Không có thuyền thì chịu

            // Ẩn/hiện cơ thể
            if (_modelRenderers != null)
            {
                foreach (var r in _modelRenderers) 
                {
                    if (r != null) r.enabled = !isEmbarking;
                }
            }
            // Hiện/ẩn thuyền
            _spawnedBoat.SetActive(isEmbarking);
        }

        // Logic Tấn công
        public void Attack(CivUnit enemy)
        {
            if (currentMP <= 0)
            {
                Debug.Log($"<color=orange>[Chiến tranh]</color> {name} đã hết MP, không thể vung kiếm!");
                return;
            }

            if (enemy.Object != null)
            {
                Rpc_PlayAttackVisuals(enemy.Object);
            }
        }

        [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
        public void Rpc_PlayAttackVisuals(NetworkObject enemyObj)
        {
            CivUnit enemy = enemyObj.GetComponent<CivUnit>();
            if (enemy != null) StartCoroutine(AttackSequence(enemy));
        }

        private IEnumerator AttackSequence(CivUnit enemy)
        {
            // Trừ 1 MP khi chém
            if (HasStateAuthority) currentMP -= 1;

            // Xoay mặt về phía kẻ địch
            Vector3 dir = (enemy.transform.position - transform.position).normalized;
            dir.y = 0;
            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
                if (rotationNode != null) rotationNode.rotation = targetRot;
                else transform.rotation = targetRot;
                
                // Thuyền cũng phải xoay mặt về đích
                if (_spawnedBoat != null) _spawnedBoat.transform.rotation = targetRot;
            }

            // Kích hoạt Animation
            SafeSetAnimTrigger(attackTriggerParam);
            
            // Phát âm thanh Cannon/Gươm vung
            if (CivAudioManager.Instance != null) CivAudioManager.Instance.PlayCannon();

            // Đợi 0.5s cho khớp với nhịp gươm vung xuống
            yield return new WaitForSeconds(0.5f);

            // Kiểm tra xem địch còn sống không trước khi trừ máu
            Debug.Log($"[CombatTrace] AttackSequence for {name}: HasStateAuthority={HasStateAuthority}, Enemy={enemy?.name}, Enemy.Object={enemy?.Object}");
            if (HasStateAuthority && enemy != null && enemy.Object != null)
            {
                Debug.Log($"[CombatTrace] Calling Rpc_TakeDamage on {enemy.name} from {name}. Damage: {combatStrength}");
                enemy.Rpc_TakeDamage(combatStrength, Runner.LocalPlayer);
                Debug.Log($"<color=red>[Bạo lực]</color> {name} vừa chém {enemy.name} mất {combatStrength} HP!");
            }
        }

        private void SafeSetAnimBool(string paramName, bool value)
        {
            if (anim == null || string.IsNullOrEmpty(paramName)) return;
            foreach (var p in anim.parameters) { if (p.name == paramName) { anim.SetBool(paramName, value); return; } }
        }

        private void SafeSetAnimTrigger(string paramName)
        {
            if (anim == null || string.IsNullOrEmpty(paramName)) return;
            foreach (var p in anim.parameters) { if (p.name == paramName) { anim.SetTrigger(paramName); return; } }
        }

        // ==========================================
        // CƠ CHẾ XÂY DỰNG (WORKER SYSTEM)
        // ==========================================
        public void StartBuilding(CivImprovementData project, Vector3Int tilePos)
        {
            if (unitType != UnitType.Worker) return;
            
            var civTile = CivTileManager.Instance.GetCivTile(tilePos);
            if (civTile == null) return;

            // Kiểm tra điều kiện loại đất
            if (project.validTerrains == null || !project.validTerrains.Contains(civTile.terrainData.terrainType))
            {
                Debug.Log($"<color=orange>[Xây dựng]</color> Không thể xây {project.improvementName} trên địa hình {civTile.terrainData.terrainType}");
                return;
            }

            // Khóa đất
            if (civTile.terrainData.IsBeingWorked)
            {
                Debug.Log($"<color=orange>[Xây dựng]</color> Ô đất này đã có thợ khác đang cắm cọc rồi!");
                return;
            }

            // Khởi tạo tiến độ
            workerState = WorkerState.Working;
            targetTile = tilePos;
            currentProject = project;
            turnsRemaining = project.turnsToBuild;
            
            // Tách riêng dữ liệu ô đất khỏi ScriptableObject dùng chung để không làm ảnh hưởng các ô khác
            if (!civTile.terrainData.name.EndsWith("(Clone)"))
            {
                civTile.terrainData = UnityEngine.Object.Instantiate(civTile.terrainData);
            }

            // Xóa sạch điểm hành động (Action Point)
            currentMP = 0;
            civTile.terrainData.IsBeingWorked = true;

            Debug.Log($"<color=cyan>[Xây dựng]</color> Bắt đầu thi công {project.improvementName} tại {targetTile}. Cần {turnsRemaining} lượt nữa.");
            
            // Kích hoạt Animation Xây dựng (Kevin Iglesias)
            SafeSetAnimTrigger(project.workAnimationTrigger);
        }

        public void CancelBuilding()
        {
            if (workerState != WorkerState.Working) return;

            var civTile = CivTileManager.Instance.GetCivTile(targetTile);
            if (civTile != null)
            {
                civTile.terrainData.IsBeingWorked = false;
            }

            // Tắt Animation
            if (anim != null) anim.CrossFade("Idle", 0.2f);

            workerState = WorkerState.Idle;
            currentProject = null;
            turnsRemaining = 0;
            
            Debug.Log($"<color=yellow>[Hủy Xây dựng]</color> Đã dỡ bỏ công trường.");
        }

        public void FinishBuildingAnimation()
        {
            // Tắt Animation: Ép lính quay về trạng thái đứng chơi (Idle)
            if (anim != null) anim.CrossFade("Idle", 0.2f);
        }
    }
}
