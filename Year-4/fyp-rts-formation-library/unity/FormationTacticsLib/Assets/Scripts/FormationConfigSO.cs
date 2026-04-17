using System.Collections.Generic;
using UnityEngine;

/*
 * Formation config database
 * Stores all available formation assets
 * Allows formations to be found by ID
 */

[CreateAssetMenu(menuName = "Formations/Formation Config")]
public class FormationConfigSO : ScriptableObject
{
    [SerializeField] private List<FormationTypeSO> formations = new List<FormationTypeSO>();

    public FormationTypeSO GetById(string id)
    {
        // Loop through all stored formations
        for (int i = 0; i < formations.Count; i++)
        {
            // Return the matching formation
            if (formations[i].formationID == id)
                return formations[i];
        }

        // Nothing matched this ID
        return null;
    }

    public List<FormationTypeSO> GetAll()
    {
        return formations;
    }
}