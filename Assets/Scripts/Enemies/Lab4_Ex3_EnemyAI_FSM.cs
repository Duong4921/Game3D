using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class Lab4_Ex3_EnemyAI_FSM : MonoBehaviour
{
    public Transform target;
    public float normalSpeed = 3f;
    public float dashSpeed = 6f;
    
    [Header("Cài đặt Bước Nhảy (Jump)")]
    public float jumpHeight = 1.5f;   
    public float jumpDuration = 0.8f; 

    [Header("Debug Kẹt Góc")]
    public bool enableStuckDebug = true;
    private float _stuckTimer = 0f;
    private Vector3 _lastPosition;
    private float _pingTimer = 0f;

    [Header("Hiệu ứng Trúng Đạn")]
    public Renderer enemyRenderer;
    private Color _originalColor;

    private NavMeshAgent _agent;
    private float _totalDistance;

    public enum EnemyState
    {
        Walking,
        Dashing,
        Jumping 
    }

    public EnemyState currentState = EnemyState.Walking;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = normalSpeed;
        
        _agent.autoTraverseOffMeshLink = false;
        
        // Tìm lớp áo (Renderer) để chuẩn bị đổi màu
        if (enemyRenderer == null) enemyRenderer = GetComponentInChildren<Renderer>();
        if (enemyRenderer != null) _originalColor = enemyRenderer.material.color;

        if (target != null)
        {
            _agent.SetDestination(target.position);
            _totalDistance = Vector3.Distance(transform.position, target.position);
            _lastPosition = transform.position;
        }
    }

    void Update()
    {
        if (target == null) return;

        // TÍNH NĂNG DEBUG KẸT GÓC & PING LOG LIÊN TỤC
        if (enableStuckDebug && currentState != EnemyState.Jumping)
        {
            _pingTimer += Time.deltaTime;
            if (_pingTimer > 2.0f)
            {
                float straightDist = Vector3.Distance(transform.position, target.position);
                Debug.Log($"[Ping AI] Vận tốc: {_agent.velocity.magnitude:F2} | " +
                          $"Cách đích (Chim bay): {straightDist:F2}m | " +
                          $"Cách đích (Lưới): {_agent.remainingDistance:F2}m | " +
                          $"Tình trạng Lưới: {_agent.pathStatus}");
                
                // Nếu báo PathPartial nghĩa là đường đi bị đứt đoạn, quái đi tới rìa thảm xanh rồi khựng lại
                if (_agent.pathStatus == NavMeshPathStatus.PathPartial)
                {
                    Debug.LogError($"[CHẨN ĐOÁN LỖI KẸT] Đường dò tìm bị ĐỨT (PathPartial)! Quái vật bị khựng lại vì thảm xanh NavMesh bị đứt đoạn tại {transform.position}. Hãy kiểm tra xem bạn đã đặt NavMesh Link bắc qua đoạn đứt này chưa!");
                }

                _pingTimer = 0f;
            }

            if (_agent.velocity.magnitude < 0.1f && _agent.remainingDistance > 1.0f)
            {
                _stuckTimer += Time.deltaTime;
                
                if (_stuckTimer > 1.5f)
                {
                    Debug.LogWarning($"[DEBUG AI] Quái vật đang BỊ KẸT TẠI: {transform.position}. Vận tốc {_agent.velocity.magnitude:F2}.");
                    _stuckTimer = 0f;
                }
            }
            else
            {
                _stuckTimer = 0f;
            }
        }

        float remainingDistance = Vector3.Distance(transform.position, target.position);

        float targetSpeed = normalSpeed;

        switch (currentState)
        {
            case EnemyState.Walking:
                targetSpeed = normalSpeed;
                if (remainingDistance <= _totalDistance * 0.5f)
                {
                    ChangeState(EnemyState.Dashing);
                }
                
                if (_agent.isOnOffMeshLink)
                {
                    ChangeState(EnemyState.Jumping);
                    StartCoroutine(ParabolaJump());
                }
                break;

            case EnemyState.Dashing:
                targetSpeed = dashSpeed;
                
                if (_agent.isOnOffMeshLink)
                {
                    ChangeState(EnemyState.Jumping);
                    StartCoroutine(ParabolaJump());
                }
                break;

            case EnemyState.Jumping:
                break;
        }

        // --- CƠ CHẾ PHANH (BRAKING) KHI VÀO CUA ---
        if (currentState != EnemyState.Jumping && _agent.hasPath)
        {
            // steeringTarget là điểm rẽ tiếp theo. 
            // Nếu mảng corners > 2 nghĩa là điểm rẽ này chưa phải là đích đến cuối cùng.
            float distanceToNextTurn = Vector3.Distance(transform.position, _agent.steeringTarget);
            
            if (distanceToNextTurn < 1.5f && _agent.path.corners.Length > 2)
            {
                // Giảm tốc độ mục tiêu xuống còn 30% để quái lượn góc mượt mà
                targetSpeed *= 0.3f;
            }

            // Chuyển đổi tốc độ từ từ (Lerp) giống như rà phanh xe
            _agent.speed = Mathf.Lerp(_agent.speed, targetSpeed, Time.deltaTime * 5f);
        }
    }

    void ChangeState(EnemyState newState)
    {
        currentState = newState;
    }

    IEnumerator ParabolaJump()
    {
        _agent.updateRotation = false;

        OffMeshLinkData data = _agent.currentOffMeshLinkData;
        Vector3 startPos = _agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * _agent.baseOffset;

        float normalizedTime = 0.0f;

        while (normalizedTime < 1.0f)
        {
            float yOffset = jumpHeight * 4f * (normalizedTime - normalizedTime * normalizedTime); 
            
            _agent.transform.position = Vector3.Lerp(startPos, endPos, normalizedTime) + yOffset * Vector3.up;

            Vector3 direction = (endPos - startPos).normalized;
            direction.y = 0; 
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                _agent.transform.rotation = Quaternion.Slerp(_agent.transform.rotation, lookRotation, Time.deltaTime * 10f);
            }

            normalizedTime += Time.deltaTime / jumpDuration;
            yield return null;
        }

        _agent.transform.position = endPos;
        _agent.updateRotation = true;
        _agent.CompleteOffMeshLink();

        ChangeState(EnemyState.Walking);
    }

    // --- HIỆU ỨNG TRÚNG ĐẠN ---
    public void TakeDamage()
    {
        if (enemyRenderer != null && gameObject.activeInHierarchy)
        {
            StartCoroutine(FlashRoutine());
        }
    }

    IEnumerator FlashRoutine()
    {
        // Chớp đỏ
        enemyRenderer.material.color = Color.red;
        
        // Đợi 0.1 giây
        yield return new WaitForSeconds(0.5f);
        
        // Trả về màu cũ
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = _originalColor;
        }
    }
}
