using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/*
 * Manages unit selection and basic RTS movement handling
 * Responsible for:
 * - Selecting and deselecting units
 * - Shift multi-select
 * - Right click movement
 * - Passing selected units into the formation system
 */

public class UnitSelectionManager : MonoBehaviour
{
    // A Singleton instance to allow global access to the selection manager
    public static UnitSelectionManager Instance { get; set; }

    // All selectable units currently active in the scene
    // Units register themselves through Unit.cs
    public List<GameObject> allUnitsList = new List<GameObject>();

    // Units that are currently selected
    public List<GameObject> unitsSelected = new List<GameObject>();

    // Raycast layers
    // clickable = units / selectable objects
    // ground = terrain plane used for right click movement
    public LayerMask clickable;
    public LayerMask ground;

    // Visual marker that shows where the player right clicked
    public GameObject groundMarker;

    [Header("Formation")]
    [SerializeField] private FormationManager formationManager;

    // Makes sure only one UnitSelectionManger exist to keep the game optimised
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    // Handles player movement, right click move and left click select
    private void Update()
    {
        // If clicking UI, do not allow selection logic to run
        // This prevents UI interactions from deselecting units
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // Still allow right click ground movement if you want later (optional)
            // For now this prevents UI clicks from deselecting units
            return;
        }

        // Left click, unit select
        if (Input.GetMouseButtonDown(0))
        {
            // Raycast from mouse into the world
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // Check if a clickable object is clicked
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, clickable))
            {
                // If shift is help, allow for multi select
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    MultiSelect(hit.collider.gameObject);
                }
                else
                {
                    SelectByClicking(hit.collider.gameObject);
                }
            }
            else // If not hitting a clickable unit Deselect all units
            {
                // Clicking empty space clears selection (unless holding shift)
                if (Input.GetKey(KeyCode.LeftShift) == false)
                {
                    DeselectAll();
                }
            }
        }

        // Right click, unit movement but only if a unit is selected
        if (Input.GetMouseButtonDown(1) && unitsSelected.Count > 0)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // Check if a ground object is clicked
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, ground))
            {
                // Move ground marker to clicked position
                groundMarker.transform.position = hit.point;

                // In the future if there is an animation, this will trigger a ground marker animation/effect
                // Toggling active forces OnEnable / visual refresh
                groundMarker.SetActive(false);
                groundMarker.SetActive(true);

                // Formation based movement call
                // FormationManager handles slot calculation, MovementController handles movement system
                formationManager.MoveInFormation(hit.point);
            }
        }
    }

    // Adds/Removes units from current selection when using shift
    private void MultiSelect(GameObject unit)
    {
        // If the unit is not already selected, add it 
        if (unitsSelected.Contains(unit) == false)
        {
            unitsSelected.Add(unit);
            SelectUnit(unit, true);
        }
        // If already selected, remove it
        else
        {
            SelectUnit(unit, false);
            unitsSelected.Remove(unit);
        }

        // Push selection state into the formation system
        SyncFormationSelection();
    }

    // Deselects all selected units
    public void DeselectAll()
    {
        foreach (var unit in unitsSelected)
        {
            SelectUnit(unit, false);
        }

        // If no units are selected, hide the ground marker
        groundMarker.SetActive(false);
        unitsSelected.Clear();

        // Push empty selection into formation system
        SyncFormationSelection();
    }

    // Selects only a single unit and deselects all other
    private void SelectByClicking(GameObject unit)
    {
        // Click selection is single select (unless shift handled above)
        DeselectAll();

        unitsSelected.Add(unit);
        SelectUnit(unit, true);

        SyncFormationSelection();
    }

    private void SelectUnit(GameObject unit, bool isSelected)
    {
        // Visual indicator + movement permission
        TriggerSelectionIndicator(unit, isSelected);
        EnableUnitMovement(unit, isSelected);
    }

    // Enables and disables unit movement
    private void EnableUnitMovement(GameObject unit, bool shouldMove)
    {
        // UnitMovement is only enabled when a unit is selected
        // This keeps movement scripts inactive for non-selected units
        unit.GetComponent<UnitMovement>().enabled = shouldMove;
    }

    // Shows and hides unit selection indicator
    private void TriggerSelectionIndicator(GameObject unit, bool isVisable)
    {
        // The indicator is the first child of the unit object
        unit.transform.GetChild(0).gameObject.SetActive(isVisable);
    }

    // Used by drag selection
    internal void DragSelect(GameObject unit)
    {
        // Drag selection only adds units 
        if (unitsSelected.Contains(unit) == false)
        {
            unitsSelected.Add(unit);
            SelectUnit(unit, true);

            SyncFormationSelection();
        }
    }

    // Converts selected GameObjects into UnitAgents for FormationManager
    private void SyncFormationSelection()
    {
        List<UnitAgent> agents = new List<UnitAgent>();

        for (int i = 0; i < unitsSelected.Count; i++)
        {
            UnitAgent agent = unitsSelected[i].GetComponent<UnitAgent>();
            if (agent != null)
                agents.Add(agent);
        }

        formationManager.SetSelected(agents);
    }
}