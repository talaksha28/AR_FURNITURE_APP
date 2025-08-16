using UnityEngine;
using System.Collections.Generic;

public class FurnitureCatalogueManager : MonoBehaviour
{
    public static FurnitureCatalogueManager Instance;

    [System.Serializable]
    public class FurnitureItem
    {
        public string furnitureName;
        public Sprite furnitureImage;
        public GameObject arModelPrefab;
        [HideInInspector] public bool isLiked = false;
    }

    public List<FurnitureItem> catalogueItems = new List<FurnitureItem>();
    public GameObject furnitureItemPrefab;
    public Transform catalogueParent;

    private FurnitureItem selectedFurniture;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        PopulateCatalogue();
    }

    public void PopulateCatalogue()
    {
        foreach (Transform child in catalogueParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var item in catalogueItems)
        {
            GameObject go = Instantiate(furnitureItemPrefab, catalogueParent);
            FurnitureItemUI ui = go.GetComponent<FurnitureItemUI>();
            ui.SetFurnitureData(item, false); // false = internal item
        }
    }

    public void RefreshCatalogueHearts()
    {
        foreach (Transform child in catalogueParent)
        {
            FurnitureItemUI ui = child.GetComponent<FurnitureItemUI>();
            if (ui != null)
            {
                ui.UpdateHeartIcon();
            }
        }
    }

    public void SetSelectedFurniture(FurnitureItem item)
    {
        selectedFurniture = item;
    }

    public FurnitureItem GetSelectedFurniture()
    {
        return selectedFurniture;
    }
}