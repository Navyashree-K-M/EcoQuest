
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARBinSpawner : MonoBehaviour
{
    [Header("AR References")]
    public ARPlaneManager planeManager;
    public MissionManager missionManager;

    [Header("Bin Prefab")]
    public GameObject recyclingBinsPrefab;

    private bool binsSpawned = false;

    void Update()
    {
        if (binsSpawned || missionManager == null)
            return;

        if (!missionManager.IsCompleted)
            return;

        if (planeManager == null || recyclingBinsPrefab == null)
            return;

        Camera arCamera = Camera.main;

        if (arCamera == null)
            return;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.trackingState != TrackingState.Tracking)
                continue;

            if (plane.alignment != PlaneAlignment.HorizontalUp)
                continue;

            if (plane.subsumedBy != null)
                continue;

            Vector3 spawnPosition =
                plane.transform.TransformPoint(plane.center);

            Vector3 forward = Vector3.ProjectOnPlane(
                arCamera.transform.forward,
                Vector3.up
            ).normalized;

            if (forward.sqrMagnitude < 0.001f)
                continue;

            spawnPosition += forward * 0.7f;

            Instantiate(
                recyclingBinsPrefab,
                spawnPosition,
                Quaternion.identity
            );

            binsSpawned = true;

            Debug.Log("EcoQuest: Recycling bins spawned!");

            break;
        }
    }
}
