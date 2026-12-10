
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTapToPlace : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject objectToPlace;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            PlaceObject(touch.position);
        }
    }

    void PlaceObject(Vector2 touchPosition)
    {
        if (raycastManager.Raycast(
            touchPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            Instantiate(
                objectToPlace,
                hitPose.position,
                hitPose.rotation
            );

            Debug.Log("EcoQuest object placed!");
        }
        else
        {
            Debug.Log("No detected surface. Scan the area again.");
        }
    }
}
