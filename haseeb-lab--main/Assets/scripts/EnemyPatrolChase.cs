using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyPatrolChase : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;

    public float detectionRadius = 6f;
    public float loseRadius = 9f;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;

    private NavMeshAgent agent;
    private Animator animator;

    private int waypointIndex = 0;
    private bool chasing = false;
    private float nextUpdate;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        agent.speed = patrolSpeed;
        GoToWaypoint();
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position);

        if (!chasing && distance <= detectionRadius)
        {
            chasing = true;
            agent.speed = chaseSpeed;
            Debug.Log("Enemy state: CHASE");
        }

        else if (chasing && distance >= loseRadius)
        {
            chasing = false;
            agent.speed = patrolSpeed;
            GoToWaypoint();
            Debug.Log("Enemy state: PATROL");
        }

        if (chasing)
        {
            if (Time.time >= nextUpdate)
            {
                nextUpdate = Time.time + 0.2f;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            if (!agent.pathPending &&
                agent.remainingDistance <= 0.5f)
            {
                waypointIndex =
                    (waypointIndex + 1) % patrolPoints.Length;

                GoToWaypoint();
            }
        }

        if (animator != null)
        {
            animator.SetFloat("Speed",
                agent.velocity.magnitude / chaseSpeed);
        }
    }

    private void GoToWaypoint()
    {
        if (patrolPoints.Length > 0)
            agent.SetDestination(
                patrolPoints[waypointIndex].position);
    }
}