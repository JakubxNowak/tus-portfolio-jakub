using UnityEngine;
using UnityEngine.AI;

/*
 * Handles movement for an individual unit using NavMesh
 * This script does not read player input directly
 * Move commands are sent from the selection and formation systems
 * UnitSelectionManager -> FormationManager -> MovementController
 */

[RequireComponent(typeof(NavMeshAgent))]
public class UnitMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void MoveTo(Vector3 destination)
    {
        agent.SetDestination(destination);
    }
}

