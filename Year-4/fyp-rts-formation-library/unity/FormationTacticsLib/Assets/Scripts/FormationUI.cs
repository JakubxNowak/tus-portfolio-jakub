using UnityEngine;

/*
 * Controls the formation UI panel
 * Shows the panel when units are selected
 * Hides the panel when no units are selected
 */

public class FormationUI : MonoBehaviour
{
    [SerializeField] private GameObject formationPanel;

    // Tracks current panel state 
    private bool panelVisible;

    private void Start()
    {
        formationPanel.SetActive(false);
        panelVisible = false;
    }

    private void Update()
    {
        // Show panel if at least one unit is selected
        bool shouldShow = UnitSelectionManager.Instance.unitsSelected.Count > 0;

        // Only update panel state when it changes
        if (shouldShow != panelVisible)
        {
            formationPanel.SetActive(shouldShow);
            panelVisible = shouldShow;
        }
    }
}