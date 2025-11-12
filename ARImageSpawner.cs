using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ARImageSpawner : MonoBehaviour
{
    public GameObject earthPrefab; // Assign your sphere prefab here
    private ARTrackedImageManager trackedImageManager;
    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            // Spawn sphere when image detected
            GameObject prefab = Instantiate(earthPrefab, trackedImage.transform);
            prefab.transform.localPosition = Vector3.zero;
            prefab.transform.localRotation = Quaternion.identity;
            prefab.transform.localScale = Vector3.one * 0.1f; // adjust Earth size
            spawnedPrefabs[trackedImage.referenceImage.name] = prefab;
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            // Show/hide Earth based on tracking state
            if (spawnedPrefabs.TryGetValue(trackedImage.referenceImage.name, out GameObject prefab))
            {
                prefab.SetActive(trackedImage.trackingState == TrackingState.Tracking);
            }
        }

        foreach (var trackedImage in eventArgs.removed)
        {
            // Remove prefab if image lost
            if (spawnedPrefabs.TryGetValue(trackedImage.referenceImage.name, out GameObject prefab))
            {
                Destroy(prefab);
                spawnedPrefabs.Remove(trackedImage.referenceImage.name);
            }
        }
    }
}
