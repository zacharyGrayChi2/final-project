using UnityEngine;
using UnityEngine.AI; // 1. Import NavMesh namespace

public class EnemyMovement : MonoBehaviour
{
    public Transform player; // 2. Reference to the Player
    private NavMeshAgent navMeshAgent; // 2. NavMeshAgent reference

    // Start is called before the first frame update
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>(); // 3. Assign NavMeshAgent
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null) // 4. Set enemy destination
        {
            navMeshAgent.SetDestination(player.position);
        }
    }
}

