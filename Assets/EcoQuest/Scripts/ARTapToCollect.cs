
using UnityEngine;
using UnityEngine.EventSystems;

public class ARTapToCollect : MonoBehaviour
{
    public Camera arCamera;
    public MissionManager missionManager;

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

        Ray ray = arCamera.ScreenPointToRay(touch.position);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            WasteItem waste =
                hit.collider.GetComponentInParent<WasteItem>();

            if (waste != null)
            {
                bool accepted = missionManager.CollectWaste(waste);

                if (accepted)
                    waste.Collect();
            }
        }
    }
}

