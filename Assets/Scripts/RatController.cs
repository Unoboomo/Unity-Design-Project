using UnityEngine;
using UnityEngine.AI;

public class RatController : MonoBehaviour
{
    public Transform target_player;
    public float follow_distance;

    private NavMeshAgent self_agent;
    private bool following_player = true;

    private void Start()
    {
        self_agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (self_agent == null)
        {
            Debug.Log("Cannot update for a pet with no navmesh agent");
            return;
        }

        if (following_player)
        {
            if (Vector3.Distance(transform.position, target_player.position) > follow_distance)
            {
                self_agent.SetDestination(target_player.position);
            }
            else
            {
                self_agent.ResetPath();
            }
        }
    }
    public void RatGoTo(Vector3 pos)
    {
        following_player = false;
        self_agent.SetDestination(pos);
    }

    public void Whistle()
    {
        following_player = true;
    }
}

