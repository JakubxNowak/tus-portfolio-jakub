using UnityEngine;

/*
 * This script is a basic unit in the game
 * Using the UnitSelectionManger it automatically registers the unit
 * when it is created and removes it when it is destroyed
 */
public class Unit : MonoBehaviour
{
    void Start()
    {
        UnitSelectionManager.Instance.allUnitsList.Add(gameObject);
    }

    private void OnDestroy()
    {
        UnitSelectionManager.Instance.allUnitsList.Remove(gameObject);
    }
}