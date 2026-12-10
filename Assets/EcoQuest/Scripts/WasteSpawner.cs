
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class WasteSpawner : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;

    [Header("Waste Prefabs")]
    public GameObject[] wastePrefabs;

    [Header("Mission Settings")]
    public int spawnCount = 5;

    private bool hasSpawned = false;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private Vector3[] spawnPositions =
    {
        new Vector3(-0.35f, 0f, 0.25f),
        new Vector3(0f, 0f, 0.25f),
        new Vector3(0.35f, 0f, 0.25f),
        new Vector3(-0.18f, 0f, -0.15f),
        new Vector3(0.18f, 0f, -0.15f)
    };

    void Update()
    {
        if (hasSpawned)
            return;

        // Check the centre of the phone screen
        Vector2 screenCentre = new Vector2(
            Screen.width / 2f,
            Screen.height / 2f
        );

        // Wait until ARCore detects a real surface
        if (raycastManager.Raycast(
            screenCentre,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            SpawnWaste(hits[0].pose);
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

            Vector3 offset = spawnPositions[i % spawnPositions.Length];

            // Lift each object by half its height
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
