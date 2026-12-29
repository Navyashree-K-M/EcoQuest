
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class WasteSpawner : MonoBehaviour
{
    [Header("AR References")]
    public ARPlaneManager planeManager;

    [Header("Waste Prefabs")]
    public GameObject[] wastePrefabs;

    [Header("Mission Settings")]
    public int spawnCount = 5;

    private bool hasSpawned = false;

    private Vector3[] spawnPositions =
    {  
        new Vector3(-0.20f, 0f, 0.15f),
        new Vector3(0f, 0f, 0.15f),
        new Vector3(0.20f, 0f, 0.15f),
        new Vector3(-0.20f, 0f, -0.15f),
        new Vector3(0f, 0f, -0.15f),
        new Vector3(0.20f, 0f, -0.15f)
    };

    void Update()
    {
        if (hasSpawned || planeManager == null)
            return;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (plane.trackingState != TrackingState.Tracking)
                continue;

            if (plane.alignment != PlaneAlignment.HorizontalUp)
                continue;

            if (plane.subsumedBy != null)
                continue;

            Pose planePose = new Pose(
                plane.transform.TransformPoint(plane.center),
                plane.transform.rotation
            );

            SpawnWaste(planePose);
            return;
        }
    }

    void SpawnWaste(Pose hitPose)
    {
        if (wastePrefabs == null || wastePrefabs.Length == 0)
        {
            Debug.LogError("Please assign waste prefabs!");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefab =
                wastePrefabs[i % wastePrefabs.Length];

            if (prefab == null)
                continue;

            Vector3 offset =
                spawnPositions[i % spawnPositions.Length];

            offset.y += prefab.transform.localScale.y / 2f;

            Vector3 spawnPosition =
                hitPose.position + hitPose.rotation * offset;

            Instantiate(
                prefab,
                spawnPosition,
                hitPose.rotation
            );
        }

        hasSpawned = true;

        Debug.Log("EcoQuest: Waste items spawned successfully!");
    }
}
