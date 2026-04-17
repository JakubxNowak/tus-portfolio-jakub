using System.Collections.Generic;
using UnityEngine;

/*
 * Circle formation
 * Places units evenly around a circle
 * Uses angle step to spread units equally
 */

[CreateAssetMenu(menuName = "Formations/Circle Formation")]
public class CircleSO : FormationTypeSO
{
    // Radius of the circle 
    public float radius = 1f;

    public override List<Vector3> GenerateOffsets(int unitCount)
    {
        // List to store slot positions
        List<Vector3> offsets = new List<Vector3>();

        // Angle between each unit
        float angleStep = 360f / unitCount;

        // Loop through each unit
        for (int i = 0; i < unitCount; i++)
        {
            // Convert angle to radians
            float angle = i * angleStep * Mathf.Deg2Rad;

            // Calculate position around the circle
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            // Add offset (Y stays 0)
            offsets.Add(new Vector3(x, 0f, z));
        }

        return offsets;
    }
}