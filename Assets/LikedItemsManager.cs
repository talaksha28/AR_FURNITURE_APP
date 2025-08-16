using System.Collections.Generic;
using UnityEngine;

public class LikedItemsManager : MonoBehaviour
{
    public static LikedItemsManager Instance;

    private List<FurnitureCatalogueManager.FurnitureItem> likedItems = new List<FurnitureCatalogueManager.FurnitureItem>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddToLikedItems(FurnitureCatalogueManager.FurnitureItem item)
    {
        if (item != null && !likedItems.Contains(item))
            likedItems.Add(item);
    }

    public void RemoveFromLikedItems(FurnitureCatalogueManager.FurnitureItem item)
    {
        if (item != null && likedItems.Contains(item))
            likedItems.Remove(item);
    }

    public List<FurnitureCatalogueManager.FurnitureItem> GetAllLikedItems()
    {
        return likedItems;
    }
}
