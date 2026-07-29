// Gắn script này vào: Mô hình Kẻ thù (Enemy). Đảm bảo Enemy có gắn component Rigidbody
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class De2_Cau3_EnemyFSM : MonoBehaviour
{
    public enum EnemyState { Idle, Patrol, Chase }
    
    [Header("State")]
    public EnemyState currentState = EnemyState.Idle;

    [Header("Settings")]
    public Transform player;
    public Transform patrolPointA;
    public Transform patrolPointB;
    public Transform patrolPointC;
    public float moveSpeed = 3f;
    public float chaseDistance = 6f;

    private Transform currentPatrolTarget;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentPatrolTarget = patrolPointA;
        currentState = EnemyState.Patrol;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Chuyển đổi trạng thái
        if (distanceToPlayer <= chaseDistance)
        {
            currentState = EnemyState.Chase;
        }
        else if (currentState == EnemyState.Chase && distanceToPlayer > chaseDistance)
        {
            currentState = EnemyState.Patrol;
        }

        // Thực thi trạng thái (Sử dụng Rigidbody.MovePosition cho chuẩn vật lý)
        switch (currentState)
        {
            case EnemyState.Idle:
                // Không làm gì cả
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                break;
            case EnemyState.Patrol:
                PatrolLogic();
                break;
            case EnemyState.Chase:
                ChaseLogic();
                break;
        }
    }

    private void PatrolLogic()
    {
        if (currentPatrolTarget == null) return;

        Vector3 direction = (currentPatrolTarget.position - transform.position).normalized;
        direction.y = 0; // Giữ nguyên trục Y để không bay lên
        
        Vector3 newPos = transform.position + direction * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        if (direction != Vector3.zero)
            rb.MoveRotation(Quaternion.LookRotation(direction));

        if (Vector3.Distance(transform.position, currentPatrolTarget.position) < 1f)
        {
            currentPatrolTarget = (currentPatrolTarget == patrolPointA) ? patrolPointB : patrolPointA;

            currentPatrolTarget = (currentPatrolTarget == patrolPointB) ? patrolPointC : patrolPointB;

            currentPatrolTarget = (currentPatrolTarget == patrolPointC) ? patrolPointA : patrolPointB;


        }
    }

    private void ChaseLogic()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        Vector3 newPos = transform.position + direction * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        if (direction != Vector3.zero)
            rb.MoveRotation(Quaternion.LookRotation(direction));
    }
}
