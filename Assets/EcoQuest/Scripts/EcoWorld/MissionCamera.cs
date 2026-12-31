using UnityEngine;

public class MissionCamera : MonoBehaviour
{
    // Called by a button: move the camera to the chosen view point
    public void GoTo(Transform viewPoint)
    {
        transform.SetPositionAndRotation(viewPoint.position, viewPoint.rotation);
    }
}