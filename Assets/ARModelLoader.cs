using UnityEngine;
using Vuforia;

public class ARModelLoader : MonoBehaviour
{
    public GameObject defaultFurniturePrefab;  // Default 3D model
    private static GameObject furnitureModelToPlace;

    void Start()
    {
        if (furnitureModelToPlace != null)
        {
            Instantiate(furnitureModelToPlace, transform.position, Quaternion.identity, transform);
        }
        else
        {
            Debug.LogError("No furniture model assigned!");
        }
    }

    public static void SetFurnitureModel(GameObject model)
    {
        furnitureModelToPlace = model;
    }
}