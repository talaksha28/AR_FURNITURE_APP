using System.Collections.Generic;
using UnityEngine;

public class MarkerlessMultiViewManager : MonoBehaviour
{
    public Transform spawnArea; // assign a plane or empty object in AR scene
    public float spacing = 0.5f;

    void Start()
    {
        Vector3 startPosition = spawnArea.position;
        int index = 0;

        foreach (GameObject model in MarkerlessItemTransfer.selectedModels)
        {
            Vector3 offset = new Vector3(index * spacing, 0, 0); // adjust spacing logic as needed
            Instantiate(model, startPosition + offset, Quaternion.identity, spawnArea);
            index++;
        }
    }
}
