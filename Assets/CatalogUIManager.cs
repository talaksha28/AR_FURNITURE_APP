// ===========================
// Updated UIManager.cs
// ===========================
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject homePanel;
    public GameObject likedItemsPanel;
    public GameObject externalItemsPanel;
    public GameObject cataloguePanel;

    // External Brand Panels
    public GameObject amazonPanel;
    public GameObject ikeaPanel;
    public GameObject pepperfryPanel;

    // Subcategory Panels
    public GameObject amazonChairsPanel;
    public GameObject amazonTablesPanel;
    public GameObject amazonSofasPanel;

    public GameObject ikeaChairsPanel;
    public GameObject ikeaTablesPanel;
    public GameObject ikeaSofasPanel;

    public GameObject pepperfryChairsPanel;
    public GameObject pepperfryTablesPanel;
    public GameObject pepperfrySofasPanel;

    public void ShowLikedItemsPage()
    {
        if (likedItemsPanel != null)
            BackNavigationManager.Instance.NavigateTo(likedItemsPanel);
    }

    public void ShowExternalItemsPage()
    {
        if (externalItemsPanel != null)
            BackNavigationManager.Instance.NavigateTo(externalItemsPanel);
    }

    public void ShowCataloguePage()
    {
        if (cataloguePanel != null)
            BackNavigationManager.Instance.NavigateTo(cataloguePanel);
    }

    public void ShowHomePage()
    {
        if (homePanel != null)
            BackNavigationManager.Instance.NavigateTo(homePanel);
    }

    public void ShowAmazonPanel()
    {
        if (amazonPanel != null)
            BackNavigationManager.Instance.NavigateTo(amazonPanel);
    }

    public void ShowIkeaPanel()
    {
        if (ikeaPanel != null)
            BackNavigationManager.Instance.NavigateTo(ikeaPanel);
    }

    public void ShowPepperfryPanel()
    {
        if (pepperfryPanel != null)
            BackNavigationManager.Instance.NavigateTo(pepperfryPanel);
    }

    public void ShowAmazonChairs()
    {
        if (amazonChairsPanel != null)
            BackNavigationManager.Instance.NavigateTo(amazonChairsPanel);
    }

    public void ShowAmazonTables()
    {
        if (amazonTablesPanel != null)
            BackNavigationManager.Instance.NavigateTo(amazonTablesPanel);
    }

    public void ShowAmazonSofas()
    {
        if (amazonSofasPanel != null)
            BackNavigationManager.Instance.NavigateTo(amazonSofasPanel);
    }

    public void ShowIkeaChairs()
    {
        if (ikeaChairsPanel != null)
            BackNavigationManager.Instance.NavigateTo(ikeaChairsPanel);
    }

    public void ShowIkeaTables()
    {
        if (ikeaTablesPanel != null)
            BackNavigationManager.Instance.NavigateTo(ikeaTablesPanel);
    }

    public void ShowIkeaSofas()
    {
        if (ikeaSofasPanel != null)
            BackNavigationManager.Instance.NavigateTo(ikeaSofasPanel);
    }

    public void ShowPepperfryChairs()
    {
        if (pepperfryChairsPanel != null)
            BackNavigationManager.Instance.NavigateTo(pepperfryChairsPanel);
    }

    public void ShowPepperfryTables()
    {
        if (pepperfryTablesPanel != null)
            BackNavigationManager.Instance.NavigateTo(pepperfryTablesPanel);
    }

    public void ShowPepperfrySofas()
    {
        if (pepperfrySofasPanel != null)
            BackNavigationManager.Instance.NavigateTo(pepperfrySofasPanel);
    }
}