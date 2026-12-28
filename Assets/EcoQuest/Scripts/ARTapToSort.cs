
using UnityEngine;
using UnityEngine.EventSystems;

public class ARTapToSort : MonoBehaviour
{
    [Header("References")]
    public Camera arCamera;
    public WasteSortingManager sortingManager;
    public WasteInventoryUI inventoryUI;

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(touch.fingerId))
            return;

        if (inventoryUI == null ||
            inventoryUI.SelectedWasteIndex < 0)
            return;

        Ray ray = arCamera.ScreenPointToRay(touch.position);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            WasteBin bin =
                hit.collider.GetComponentInParent<WasteBin>();

            if (bin != null)
            {
                sortingManager.SortWaste(
                    bin.acceptedCategory
                );
            }
        }
    }
}
