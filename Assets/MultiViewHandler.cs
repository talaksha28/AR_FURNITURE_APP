// File: MultiViewHandler.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class MultiViewHandler : MonoBehaviour
{
    public void OnMultiViewClicked()
    {
        MarkerlessItemTransfer.selectedModels.Clear();

        foreach (var item in LikedItemsManager.Instance.GetAllLikedItems())
        {
            if (item.arModelPrefab != null)
                MarkerlessItemTransfer.selectedModels.Add(item.arModelPrefab);
        }

        SceneManager.LoadScene("MarkerlessARScene");
    }
}