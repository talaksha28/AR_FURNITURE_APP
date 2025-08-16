using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class TapToPlaceObject : MonoBehaviour
{
    private ARRaycastManager raycastManager;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private int currentModelIndex = 0;
    private bool allModelsPlaced = false;

    void Start()
    {
        raycastManager = FindObjectOfType<ARRaycastManager>();
        currentModelIndex = 0;
        allModelsPlaced = false;
    }

    void Update()
    {
        if (Input.touchCount == 0 || allModelsPlaced) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            // Check if there are more models to place
            if (currentModelIndex < MarkerlessItemTransfer.selectedModels.Count)
            {
                GameObject model = MarkerlessItemTransfer.selectedModels[currentModelIndex];
                if (model != null)
                {
                    Instantiate(model, hitPose.position, hitPose.rotation);
                    currentModelIndex++;
                }
            }

            // All models placed
            if (currentModelIndex >= MarkerlessItemTransfer.selectedModels.Count)
            {
                allModelsPlaced = true;
                Debug.Log("All liked models placed.");
            }
        }
    }
}
