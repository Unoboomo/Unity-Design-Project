using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private Rigidbody rb;
    public Transform player;
    public int speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null && navMeshAgent)
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
    void FixedUpdate()
    {
        if (!navMeshAgent)
        {
            int x_move_dir;
            if (player.position.x > transform.position.x)
            {
                x_move_dir = 1;
            }
            else
            {
                x_move_dir = -1;
            }
            rb.linearVelocity = (new Vector3(x_move_dir * speed, 0, 0));
        }
    }
}
