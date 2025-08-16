using UnityEngine;
using Vuforia;

public class ARFurnitureSpawner : MonoBehaviour
{
    private GameObject currentFurnitureInstance;
    private ImageTargetBehaviour imageTarget;

    void Start()
    {
        Debug.Log("ARFurnitureSpawner Loaded!");

        // Get the Image Target component
        imageTarget = GetComponent<ImageTargetBehaviour>();

        if (imageTarget != null)
        {
            imageTarget.OnTargetStatusChanged += OnMarkerDetected;
            Debug.Log("ImageTargetBehaviour found and event added.");
        }
        else
        {
            Debug.LogError("No ImageTargetBehaviour found!");
        }
    }

    private void OnMarkerDetected(ObserverBehaviour behaviour, TargetStatus status)
    {
        Debug.Log($"Marker status changed: {status.Status}");

        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            Debug.Log("Marker detected! Spawning furniture.");
            var selectedItem = FurnitureCatalogueManager.Instance?.GetSelectedFurniture();
            if (selectedItem != null && selectedItem.arModelPrefab != null)
            {
                SpawnFurniture(selectedItem.arModelPrefab);
            }
        }
        else
        {
            Debug.Log("Marker lost. Hiding furniture.");
            HideFurniture();
        }
    }

    private void SpawnFurniture(GameObject furniturePrefab)
    {
        if (currentFurnitureInstance != null)
        {
            Destroy(currentFurnitureInstance);
        }

        currentFurnitureInstance = Instantiate(furniturePrefab, imageTarget.transform.position, imageTarget.transform.rotation);
        Debug.Log("Spawned Furniture: " + furniturePrefab.name + " at " + imageTarget.transform.position);
    }

    private void HideFurniture()
    {
        if (currentFurnitureInstance != null)
        {
            Destroy(currentFurnitureInstance);
            currentFurnitureInstance = null;
            Debug.Log("Furniture hidden.");
        }
    }

    void OnDestroy()
    {
        if (imageTarget != null)
        {
            imageTarget.OnTargetStatusChanged -= OnMarkerDetected;
        }
    }
}
