using UnityEngine;

public class ARManager : MonoBehaviour
{
    public static ARManager Instance { get; private set; }

    public GameObject catalogueUI;
    public GameObject arContent;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            Debug.Log("ARManager Instance initialized.");
        }
        else
        {
            Debug.LogWarning("Duplicate ARManager instance detected and destroyed.");
            Destroy(gameObject);
        }
    }

    public void EnableARMode(GameObject returnToPanel)
    {
        if (catalogueUI != null) catalogueUI.SetActive(false);
        if (arContent != null) arContent.SetActive(true);

        if (BackNavigationManager.Instance != null)
        {
            BackNavigationManager.Instance.EnableARMode(returnToPanel);
        }
    }

    public void DisableARMode()
    {
        if (catalogueUI != null) catalogueUI.SetActive(true);
        if (arContent != null) arContent.SetActive(false);
    }
}
