using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Lab4_Ex1_EnemyMove : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent _agent;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (target != null)
        {
            // Yêu cầu Quái vật dò đường chạy tới mục tiêu
            _agent.SetDestination(target.position);
        }
    }
}
