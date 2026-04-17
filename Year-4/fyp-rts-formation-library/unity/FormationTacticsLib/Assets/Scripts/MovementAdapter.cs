using UnityEngine;

/*
 * Defines a movement interface
 * Allows FormationManager to send movement commands
 * without knowing what movement system is being used
 * This keeps the system modular
 */

public interface MovementAdapter
{
    // Move a unit to a destination
    void Move(UnitAgent agent, Vector3 destination);
}