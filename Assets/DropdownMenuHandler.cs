// ===========================
// Updated DropdownMenuHandler.cs
// ===========================
using UnityEngine;
using TMPro;

public class DropdownMenuHandler : MonoBehaviour
{
    public TMP_Dropdown navigationDropdown;

    public GameObject homePanel, cataloguePanel, likedItemsPanel, externalItemsPanel;
    public GameObject amazonPanel, ikeaPanel, pepperfryPanel;

    private void Start()
    {
        navigationDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    void OnDropdownValueChanged(int index)
    {
        switch (index)
        {
            case 0:
                BackNavigationManager.Instance.NavigateTo(homePanel);
                break;
            case 1:
                BackNavigationManager.Instance.NavigateTo(cataloguePanel);
                break;
            case 2:
                BackNavigationManager.Instance.NavigateTo(likedItemsPanel);
                break;
            case 3:
                BackNavigationManager.Instance.NavigateTo(externalItemsPanel);
                break;
            case 4:
                BackNavigationManager.Instance.NavigateTo(amazonPanel);
                break;
            case 5:
                BackNavigationManager.Instance.NavigateTo(ikeaPanel);
                break;
            case 6:
                BackNavigationManager.Instance.NavigateTo(pepperfryPanel);
                break;
        }
    }
}