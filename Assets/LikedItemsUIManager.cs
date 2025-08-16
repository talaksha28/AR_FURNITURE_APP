using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LikedItemsUIManager : MonoBehaviour
{
    public GameObject likedItemPrefab;  // Prefab with FurnitureItemUI script
    public Transform likedItemsParent;  // Grid layout container

    private void OnEnable()
    {
        RefreshLikedItems();
    }

    public void RefreshLikedItems()
    {
        foreach (Transform child in likedItemsParent)
        {
            Destroy(child.gameObject);
        }

        List<FurnitureCatalogueManager.FurnitureItem> likedItems = LikedItemsManager.Instance.GetAllLikedItems();

        foreach (var item in likedItems)
        {
            GameObject go = Instantiate(likedItemPrefab, likedItemsParent);
            FurnitureItemUI ui = go.GetComponent<FurnitureItemUI>();
            ui.SetFurnitureData(item, isExternal: item.arModelPrefab != null && !FurnitureCatalogueManager.Instance.catalogueItems.Contains(item));
        }
    }
}
