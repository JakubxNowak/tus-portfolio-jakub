using System.Collections.Generic;
using UnityEngine;

/*
 * Column formation asset
 * Responsible for:
 * - Generating a single file column formation
 * - Returning local-space slot offsets
 */

[CreateAssetMenu(menuName = "Formations/Column Formation")]
public class ColumnSO : FormationTypeSO
{
    public override List<Vector3> GenerateOffsets(int unitCount)
    {
        // List to store slot positions
        List<Vector3> offsets = new List<Vector3>();

        // Starting Z so the column is centered
        float startZ = ((unitCount - 1) * spacing) / 2f;

        // Loop through each unit
        for (int i = 0; i < unitCount; i++)
        {
            // Move backwards along Z axis
            float z = startZ - (i * spacing);

            // Add offset (Y stays 0)
            offsets.Add(new Vector3(0f, 0f, z));
        }

        return offsets;
    }
}