using UnityEngine;

public class CataloguePageManager : MonoBehaviour
{
    public GameObject chairsPanel;
    public GameObject tablesPanel;
    public GameObject sofasPanel;

    void Start()
    {
        ShowChairs();  // default panel open on start
    }

    public void ShowChairs()
    {
        Debug.Log("Showing Chairs Panel");
        chairsPanel.SetActive(true);
        tablesPanel.SetActive(false);
        sofasPanel.SetActive(false);
    }

    public void ShowTables()
    {
        Debug.Log("Showing Tables Panel");
        chairsPanel.SetActive(false);
        tablesPanel.SetActive(true);
        sofasPanel.SetActive(false);
    }

    public void ShowSofas()
    {
        Debug.Log("Showing Sofas Panel");
        chairsPanel.SetActive(false);
        tablesPanel.SetActive(false);
        sofasPanel.SetActive(true);
    }
}