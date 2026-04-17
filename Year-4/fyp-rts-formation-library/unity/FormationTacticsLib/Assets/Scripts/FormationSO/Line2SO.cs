using System.Collections.Generic;
using UnityEngine;

/*
 * Line formation asset
 * Responsible for:
 * - Generating a horizontal line formation
 * - Returning local-space slot offsets
 */

[CreateAssetMenu(menuName = "Formations/Line2 Formation")]
public class Line2SO : FormationTypeSO
{
    public override List<Vector3> GenerateOffsets(int unitCount)
    {
        // List to store slot positions
        List<Vector3> offsets = new List<Vector3>();

        // Starting X so the formation is centered
        float startX = -((unitCount - 1) * spacing) / 2f;

        // Loop through each unit
        for (int i = 0; i < unitCount; i++)
        {
            // Move backwards along X axis
            float x = startX + (i * spacing);

            // Add offset (Y stays 0)
            offsets.Add(new Vector3(x, 0f, 0f));
        }

        return offsets;
    }
}