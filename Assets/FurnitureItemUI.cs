using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class FurnitureItemUI : MonoBehaviour
{
    public Image furnitureImage;
    public TextMeshProUGUI furnitureNameText;
    public Button viewInARButton;
    public Button heartButton;
    public Sprite emptyHeartSprite;
    public Sprite filledHeartSprite;

    private FurnitureCatalogueManager.FurnitureItem currentItem;
    private bool isExternalItem = false;

    public void SetFurnitureData(FurnitureCatalogueManager.FurnitureItem data, bool isExternal = false)
    {
        if (data == null) return;

        currentItem = data;
        isExternalItem = isExternal;

        if (furnitureImage != null)
            furnitureImage.sprite = data.furnitureImage;

        if (furnitureNameText != null)
            furnitureNameText.text = data.furnitureName;

        if (viewInARButton != null)
        {
            viewInARButton.onClick.RemoveAllListeners();
            viewInARButton.onClick.AddListener(OnViewInARClicked);
        }

        if (heartButton != null)
        {
            heartButton.onClick.RemoveAllListeners();
            heartButton.onClick.AddListener(ToggleLike);
            UpdateHeartIcon();
        }
    }

    public void UpdateHeartIcon()
    {
        if (currentItem != null && heartButton != null)
        {
            heartButton.image.sprite = currentItem.isLiked ? filledHeartSprite : emptyHeartSprite;
        }
    }

    private void ToggleLike()
    {
        if (currentItem == null) return;

        currentItem.isLiked = !currentItem.isLiked;
        UpdateHeartIcon();

        if (currentItem.isLiked)
            LikedItemsManager.Instance.AddToLikedItems(currentItem);
        else
            LikedItemsManager.Instance.RemoveFromLikedItems(currentItem);

        FurnitureCatalogueManager.Instance.RefreshCatalogueHearts();
    }

    private void OnViewInARClicked()
    {
        if (!gameObject.activeInHierarchy || !gameObject.activeSelf)
        {
            Debug.Log("OnViewInARClicked ignored: GameObject is not active.");
            return;
        }

        if (currentItem == null)
        {
            Debug.Log("OnViewInARClicked: currentItem is null.");
            return;
        }

        Debug.Log("OnViewInARClicked called for item: " + currentItem.furnitureName + ", External: " + isExternalItem);

        GameObject currentPanel = transform.parent.gameObject;

        if (isExternalItem)
        {
            if (currentItem.arModelPrefab == null)
            {
                Debug.Log("External AR Model is null for item: " + currentItem.furnitureName);
                return;
            }

            MarkerlessItemTransfer.selectedModel = currentItem.arModelPrefab;
            BackNavigationManager.Instance.PushCurrentPanel(currentPanel);
            SceneManager.LoadScene("MarkerlessARScene");
        }
        else
        {
            if (ARManager.Instance == null)
            {
                Debug.Log("ARManager instance is missing.");
                return;
            }

            if (currentItem.arModelPrefab == null)
            {
                Debug.Log("Internal AR Model is null for item: " + currentItem.furnitureName);
            }

            FurnitureCatalogueManager.Instance.SetSelectedFurniture(currentItem);
            ARManager.Instance.EnableARMode(currentPanel);
        }
    }
}