using UnityEngine;
using UnityEngine.AI;

/*
 * NavMesh movement adapter
 * Uses Unity NavMeshAgent to move units
 * This is the current movement implementation used by the library
 */

public class NavMeshMovementAdapter : MonoBehaviour, MovementAdapter
{
    public void Move(UnitAgent agent, Vector3 destination)
    {
        NavMeshAgent nav = agent.NavAgent;
        nav.SetDestination(destination);
    }
}