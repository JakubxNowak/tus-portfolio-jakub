using System.Collections.Generic;
using UnityEngine;

/*
 * Base formation asset
 * Stores shared formation data
 * provides slot generation for other formations
 * Each formation type creates its own slot offsets
 */

public abstract class FormationTypeSO : ScriptableObject
{
    [Header("Formation Settings")]
    public string formationID;
    public float spacing = 1.5f;

    // Each formation returns local slot positions
    public abstract List<Vector3> GenerateOffsets(int unitCount);
}