using System.Collections.Generic;
using UnityEngine;

public class ExternalFurnitureManager : MonoBehaviour
{
    [System.Serializable]
    public class FurnitureItem
    {
        public string furnitureName;
        public Sprite furnitureImage;
        public GameObject arModelPrefab;
    }

    public List<FurnitureItem> externalItems = new List<FurnitureItem>();
    public GameObject furnitureItemPrefab;
    public Transform parentPanel;

    void Start()
    {
        PopulateExternalItems();
    }

    void PopulateExternalItems()
    {
        foreach (Transform child in parentPanel)
        {
            Destroy(child.gameObject);
        }

        foreach (var item in externalItems)
        {
            GameObject go = Instantiate(furnitureItemPrefab, parentPanel);
            FurnitureItemUI ui = go.GetComponent<FurnitureItemUI>();

            // Wrap into FurnitureCatalogueManager.FurnitureItem so we can reuse FurnitureItemUI
            FurnitureCatalogueManager.FurnitureItem wrapped = new FurnitureCatalogueManager.FurnitureItem
            {
                furnitureName = item.furnitureName,
                furnitureImage = item.furnitureImage,
                arModelPrefab = item.arModelPrefab,
                isLiked = false
            };

            ui.SetFurnitureData(wrapped, true);  // Pass true to enable markerless AR
        }
    }
}