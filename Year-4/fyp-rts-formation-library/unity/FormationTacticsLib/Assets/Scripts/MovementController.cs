using UnityEngine;

/*
 * Acts as a middle layer between FormationManager and movement system
 * Uses an adapter pattern to remain flexible
 * Allows future support for different movement types
 */

public class MovementController : MonoBehaviour
{
    // Assigned in Inspector
    // Stored as MonoBehaviour so Unity can assign it in the Inspector
    [SerializeField] MonoBehaviour movementAdapterBehaviour;

    // Cached interface reference used at runtime
    private MovementAdapter movementAdapter;
    private void Awake()
    {
        movementAdapter = (MovementAdapter)movementAdapterBehaviour;
    }
    public void Move(UnitAgent agent, Vector3 destination)
    {
        movementAdapter.Move(agent, destination);
    }
}