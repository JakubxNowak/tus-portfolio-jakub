using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script draws a drag selection box and selects units inside it
// Uses a screen-space Rect and checks units by converting world position -> screen position
public class UnitSelectionBox : MonoBehaviour
{
    // Camera used to convert world positions to screen positions
    Camera myCam;

    [SerializeField]
    RectTransform boxVisual; // UI rectangle that shows the selection area on screen

    // The actual selection area used for selection checks (screen-space)
    Rect selectionBox;

    // Mouse positions in screen-space
    Vector2 startPosition;
    Vector2 endPosition;

    private void Start()
    {
        // Cache camera once (used every drag)
        myCam = Camera.main;

        // Start with an empty box
        startPosition = Vector2.zero;
        endPosition = Vector2.zero;

        // Makes box size zero at the start
        DrawVisual();
    }

    private void Update()
    {
        // When Clicked
        if (Input.GetMouseButtonDown(0))
        {
            // Start drag position
            startPosition = Input.mousePosition;

            // Reset selection rect for this drag
            selectionBox = new Rect();
        }

        // When Dragging
        if (Input.GetMouseButton(0))
        {
            // If the box has visible size, treat this as drag-select
            // This prevents instantly selecting on a tiny click
            if (boxVisual.rect.width > 0 || boxVisual.rect.height > 0)
            {
                // Drag selection is treated as a "fresh" selection (no shift multi-select here)
                UnitSelectionManager.Instance.DeselectAll();

                // Continuously select units as the drag box moves
                SelectUnits();
            }

            // Update drag end position
            endPosition = Input.mousePosition;

            // Update UI and selection rect
            DrawVisual();
            DrawSelection();
        }

        // When Releasing
        if (Input.GetMouseButtonUp(0))
        {
            // Final selection check
            SelectUnits();

            // Clear box back to zero size
            startPosition = Vector2.zero;
            endPosition = Vector2.zero;
            DrawVisual();
        }
    }

    void DrawVisual()
    {
        // Calculate the starting and ending positions of the selection box.
        Vector2 boxStart = startPosition;
        Vector2 boxEnd = endPosition;

        // Calculate the center of the selection box.
        Vector2 boxCenter = (boxStart + boxEnd) / 2;

        // Set the position of the visual selection box based on its center.
        boxVisual.position = boxCenter;

        // Calculate the size of the selection box in both width and height.
        Vector2 boxSize = new Vector2(Mathf.Abs(boxStart.x - boxEnd.x), Mathf.Abs(boxStart.y - boxEnd.y));

        // Set the size of the visual selection box based on its calculated size.
        boxVisual.sizeDelta = boxSize;
    }

    void DrawSelection()
    {
        // Build selectionBox so xMin/xMax and yMin/yMax are always correct
        // This supports dragging in any direction (left/right, up/down)

        if (Input.mousePosition.x < startPosition.x)
        {
            selectionBox.xMin = Input.mousePosition.x;
            selectionBox.xMax = startPosition.x;
        }
        else
        {
            selectionBox.xMin = startPosition.x;
            selectionBox.xMax = Input.mousePosition.x;
        }

        if (Input.mousePosition.y < startPosition.y)
        {
            selectionBox.yMin = Input.mousePosition.y;
            selectionBox.yMax = startPosition.y;
        }
        else
        {
            selectionBox.yMin = startPosition.y;
            selectionBox.yMax = Input.mousePosition.y;
        }
    }

    void SelectUnits()
    {
        // Check all registered units and select any whose screen position is inside selectionBox
        // WorldToScreenPoint converts unit position into the same coordinate space as selectionBox
        foreach (var unit in UnitSelectionManager.Instance.allUnitsList)
        {
            if (selectionBox.Contains(myCam.WorldToScreenPoint(unit.transform.position)))
            {
                UnitSelectionManager.Instance.DragSelect(unit);
            }
        }
    }
}