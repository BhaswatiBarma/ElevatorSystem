using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIInteractionRaycaster : MonoBehaviour
{
    public float maxDistance = 10f;
    public LayerMask blockingMask;

    private EventSystem eventSystem;
    private PointerEventData pointerData;

    private GameObject currentHovered;

    void Start()
    {
        eventSystem = EventSystem.current;
        pointerData = new PointerEventData(eventSystem);
    }

    void Update()
    {
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        pointerData.position = screenCenter;

        List<RaycastResult> results = new List<RaycastResult>();
        eventSystem.RaycastAll(pointerData, results);

        GameObject newHovered = null;

        foreach (var result in results)
        {
            GameObject uiObject = result.gameObject;

            Selectable selectable = uiObject.GetComponent<Selectable>();
            if (selectable == null)
                continue;

            if (IsBlocked(result.worldPosition))
                continue;

            newHovered = uiObject;

            // Click to handle
            if (Input.GetMouseButtonDown(0))
            {
                ExecuteEvents.Execute(
                    uiObject,
                    pointerData,
                    ExecuteEvents.pointerClickHandler
                );
            }

            break;
        }

        HandleHover(newHovered);
    }

    void HandleHover(GameObject newHovered)
    {
        //Exit from old
        if (currentHovered != null && currentHovered != newHovered)
        {
            ExecuteEvents.Execute(
                currentHovered,
                pointerData,
                ExecuteEvents.pointerExitHandler
            );
        }

        //Enter new
        if (newHovered != null && currentHovered != newHovered)
        {
            ExecuteEvents.Execute(
                newHovered,
                pointerData,
                ExecuteEvents.pointerEnterHandler
            );
        }

        currentHovered = newHovered;
    }

    bool IsBlocked(Vector3 targetWorldPos)
    {
        Vector3 origin = transform.position;
        Vector3 direction = (targetWorldPos - origin).normalized;
        float distance = Vector3.Distance(origin, targetWorldPos);

        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance, blockingMask))
        {
            return true;
        }

        return false;
    }
}