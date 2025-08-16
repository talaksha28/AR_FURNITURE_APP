using UnityEngine;
using Vuforia;

public class ARSceneManager : MonoBehaviour
{
    public GameObject[] furniturePrefabs;  // Assign all furniture prefabs in Inspector
    private GameObject currentSpawnedFurniture;

    void Start()
    {
        string selectedFurniture = PlayerPrefs.GetString("SelectedFurniture", "");

        if (!string.IsNullOrEmpty(selectedFurniture))
        {
            SpawnFurniture(selectedFurniture);
        }
        else
        {
            Debug.LogError("No furniture selected for AR view.");
        }
    }

    public void SetFurnitureForAR(string furnitureName)
    {
        PlayerPrefs.SetString("SelectedFurniture", furnitureName);
        PlayerPrefs.Save();
    }

    void SpawnFurniture(string furnitureName)
    {
        foreach (GameObject prefab in furniturePrefabs)
        {
            if (prefab.name == furnitureName)
            {
                currentSpawnedFurniture = Instantiate(prefab, Vector3.zero, Quaternion.identity);
                return;
            }
        }
        Debug.LogError("Furniture prefab not found: " + furnitureName);
    }
}