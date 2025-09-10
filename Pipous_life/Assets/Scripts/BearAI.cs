using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

//https://www.youtube.com/watch?v=ieyHlYp5SLQ

public class BearAI : MonoBehaviour
{

    private Animator animator;

    private NavMeshAgent navMeshAgent;
    public float startWaitTime; // = 4;
    public float timeToRotate; // = 2;
    public float speedWalk;// = 6;
    public float speedRun; // = 9;

    public float viewRadius; // = 15;
    public float viewAngle; // = 90;
    public LayerMask playerMask;
    public LayerMask obstacleMask;
    public float meshResolution; // = 1f;
    public int edgeIterations; // = 4;
    public float edgeDistance; // = 0.5f;

    public Transform[] waypoints;
    int m_CurrentWaypointIndex;

    Vector3 m_PlayerPosition;

    float m_WaitTime;
    bool m_PlayerInRange;
    bool m_IsPatrol;
    bool m_Found_Teddy_Bear;

    // Start is called before the first frame update
    /*
     * The bear patrol around selected points and wait on each on them
     * When he sees the player he chases him to attack him
     * If he sees the teddy bear he sits and isn't harmfull anymore
     */
    void Start()
    {
        animator = GetComponent<Animator>();

        m_PlayerPosition = Vector3.zero;
        m_IsPatrol = true;
        m_Found_Teddy_Bear = false;
        m_PlayerInRange = false;
        m_WaitTime = startWaitTime;

        m_CurrentWaypointIndex = 0;
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.isStopped = false;
        navMeshAgent.speed = speedWalk;
        navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);

    }

    // Update is called once per frame
    void Update()
    {
        if (!m_Found_Teddy_Bear)
        {
            EnvironementView();
            if (!m_IsPatrol)
            {
                Chase();
            }
            else
            {
                Patrol();
            }
        }
    }

    private void Chase()
    {
        if (!m_Found_Teddy_Bear)
        {
            Move(speedRun);
            navMeshAgent.SetDestination(m_PlayerPosition);
        }
        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            if (m_WaitTime <= 0 && !m_Found_Teddy_Bear && Vector3.Distance(transform.position, GameObject.FindGameObjectWithTag("Player").transform.position) >= 6f)
            {
                m_IsPatrol = true;
                m_PlayerInRange = false;
                Move(speedWalk);
                m_WaitTime = startWaitTime;
                navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
            }
            else
            {
                if (Vector3.Distance(transform.position, GameObject.FindGameObjectWithTag("Player").transform.position) >= 2.5f)
                {
                    Stop();
                    m_WaitTime -= Time.deltaTime;

                }
            }
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !m_Found_Teddy_Bear)
        {
            animator.SetBool("Attack1", true);
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("TeddyBear"))
        {
            gameObject.GetComponent<NavMeshAgent>().isStopped = true;
            animator.SetBool("WalkForward", false);
            animator.SetBool("Run Forward", false);
            animator.SetBool("Sit", true);
            FoundTeddyBear();
        }
    }

    private void Patrol()
    {
        if (m_PlayerInRange)
        {
            Chase();
        }
        else
        {
            bool valu = navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
            if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                if (m_WaitTime <= 0)
                {
                    NextPoint();
                    Move(speedWalk);
                    m_WaitTime = startWaitTime;
                }
                else
                {
                    Stop();
                    m_WaitTime -= Time.deltaTime;
                }
            }

        }
    }

    void FoundTeddyBear()
    {
        m_Found_Teddy_Bear = true;
        gameObject.tag = "Friend";
    }

    void Move(float speed)
    {
        if (!m_IsPatrol)
        {
            animator.SetBool("Run Forward", true);
        }
        else
        {
            animator.SetBool("WalkForward", true);
        }

        animator.SetBool("Idle", false);
        navMeshAgent.isStopped = false;

        navMeshAgent.speed = speed;
    }

    void Stop()
    {
        animator.SetBool("Idle", true);
        animator.SetBool("WalkForward", false);
        animator.SetBool("Run Forward", false);

        navMeshAgent.isStopped = true;
        navMeshAgent.speed = 0;
    }

    public void NextPoint()
    {
        m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
        navMeshAgent.SetDestination(waypoints[m_CurrentWaypointIndex].position);
    }

    void EnvironementView()
    {
        Collider[] playerInRange = Physics.OverlapSphere(this.transform.position, viewRadius, playerMask);

        for (int i = 0; i < playerInRange.Length; i++)
        {
            Transform player = playerInRange[i].transform;
            Vector3 dirToPlayer = (player.position - transform.position).normalized;

            if (Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2)
            {
                float dstToPlayer = Vector3.Distance(transform.position, player.position);
                if (!Physics.Raycast(transform.position, dirToPlayer, dstToPlayer, obstacleMask))
                {
                    m_PlayerInRange = true;
                    m_PlayerPosition = player.position;

                    m_IsPatrol = false;
                }
                else
                {
                    m_PlayerInRange = false;
                }
            }
        }
    }
}

