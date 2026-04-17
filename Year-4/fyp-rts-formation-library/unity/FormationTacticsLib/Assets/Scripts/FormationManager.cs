using System.Collections.Generic;
using UnityEngine;

/*
 * Core formation controller
 * Responsible for:
 * - Storing the current selected units
 * - Storing the active formation
 * - Generating formation slots
 * - Sending move commands through MovementController
 */

public class FormationManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] FormationConfigSO formationConfig;

    [Header("References")]
    [SerializeField] MovementController movementController;

    [Header("Runtime")]
    [SerializeField] FormationTypeSO activeFormation;

    [Header("Behaviour")]
    [SerializeField] bool reformImmediatelyOnSetFormation = true;

    // Current selected units used by the formation system
    private readonly List<UnitAgent> selectedAgents = new List<UnitAgent>();

    // Stores the last valid forward direction
    // This is used when reforming in place so the formation still has a direction
    private Vector3 lastFormationForward = Vector3.forward;

    // Called when the player selection changes
    public void SetSelected(List<UnitAgent> agents)
    {
        // Replace the old selection with the new one
        selectedAgents.Clear();

        if (agents == null) return;

        // Add all valid selected agents
        for (int i = 0; i < agents.Count; i++)
        {
            if (agents[i] != null)
                selectedAgents.Add(agents[i]);
        }

        // Give selected units a slot order
        AssignSlotsFromCurrentOrder();
    }

    // Called by UI button 
    public void SetFormation(FormationTypeSO formation)
    {
        // Look up the formation from the config asset
        activeFormation = formation;

        // Assign slot order based on the current selected list
        AssignSlotsFromCurrentOrder();

        // Reform instantly if enabled
        if (!reformImmediatelyOnSetFormation) return;

        Vector3 center = GetSelectedCenterWorld();
        MoveInFormation(center);
    }

    // Called when right clicking the ground
    public void MoveInFormation(Vector3 targetPoint)
    {
        // Nothing to do if no units are selected
        if (selectedAgents.Count == 0) return;

        // If no formation is selected, move all units to the same target
        if (activeFormation == null)
        {
            for (int i = 0; i < selectedAgents.Count; i++)
            {
                movementController.Move(selectedAgents[i], targetPoint);
            }

            return;
        }

        // Ask the active formation to generate local slot offsets
        List<Vector3> slotOffsets = activeFormation.GenerateOffsets(selectedAgents.Count);

        // Convert those local offsets into world positions
        MoveUnitsToSlots(targetPoint, slotOffsets);
    }

    // Finds the average world position of the selected group
    private Vector3 GetSelectedCenterWorld()
    {
        // If nothing is selected, return zero
        if (selectedAgents.Count == 0) return Vector3.zero;

        Vector3 sum = Vector3.zero;

        // Add upp all the unit positions
        for (int i = 0; i < selectedAgents.Count; i++)
        {
            sum += selectedAgents[i].transform.position;
        }
        // Divide the number of units by the sum to get the average = centre point
        return sum / selectedAgents.Count;
    }

    // Gives units a slot index based on the current selection order
    private void AssignSlotsFromCurrentOrder()
    {
        for (int i = 0; i < selectedAgents.Count; i++)
        {
            selectedAgents[i].currentSlotIndex = i;
        }
    }

    // Converts local formation offsets into final world positions
    private void MoveUnitsToSlots(Vector3 targetPoint, List<Vector3> slotOffsets)
    {
        Vector3 center = GetSelectedCenterWorld();

        // Work out which way the formation should face
        Vector3 forward = targetPoint - center;
        forward.y = 0f;

        // If reforming in place, keep the last valid direction
        if (forward.sqrMagnitude < 0.001f)
        {
            forward = lastFormationForward;
        }
        else
        {
            forward.Normalize();
            lastFormationForward = forward;
        }

        // Right vector is used for horizontal slot placement
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        // Moves each selected unit to its assigned formation position based on its slot index
        for (int i = 0; i < selectedAgents.Count; i++)
        {
            UnitAgent agent = selectedAgents[i];
            int slotIndex = agent.currentSlotIndex;

            // Convert local slot offset into a world position
            Vector3 slotPos = targetPoint + right * slotOffsets[slotIndex].x + forward * slotOffsets[slotIndex].z;

            // Send the final move command
            movementController.Move(agent, slotPos);
        }
    }
}