using System.Collections.Generic;
using UnityEngine;

/*
 * Wedge formation asset
 * Responsible for:
 * - Generating a triangular wedge formation
 * - Returning local-space slot offsets
 */

[CreateAssetMenu(menuName = "Formations/Wedge Formation")]
public class WedgeSO : FormationTypeSO
{
    public override List<Vector3> GenerateOffsets(int unitCount)
    {
        // List to store slot positions
        List<Vector3> offsets = new List<Vector3>();

        int placed = 0;   // How many units have been placed
        int row = 0;      // Current row in the wedge

        // Keep building rows until all units are placed
        while (placed < unitCount)
        {
            int unitsInRow = row + 1;

            // Center each row
            float startX = -((unitsInRow - 1) * spacing) / 2f;

            // Move rows backwards
            float z = -(row * spacing);

            // Place units in the row
            for (int i = 0; i < unitsInRow; i++)
            {
                if (placed >= unitCount)
                    break;

                float x = startX + (i * spacing);

                offsets.Add(new Vector3(x, 0f, z));

                placed++;
            }

            row++;
        }

        return offsets;
    }
}