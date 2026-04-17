using UnityEngine;
using UnityEngine.AI;

/*
 * Represents a controllable unit in the system
 * Stores unit data needed by the formation and movement systems
 */

public class UnitAgent : MonoBehaviour
{
    // Unique unit ID
    public int unitID;

    // The slot this unit currently owns in the active formation
    public int currentSlotIndex = -1;

    [SerializeField] NavMeshAgent navAgent;

    // Public access for the movement adapter
    public NavMeshAgent NavAgent => navAgent;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }
}