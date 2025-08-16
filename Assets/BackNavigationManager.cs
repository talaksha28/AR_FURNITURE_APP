using System.Collections.Generic;
using UnityEngine;

public class BackNavigationManager : MonoBehaviour
{
    public static BackNavigationManager Instance;

    private Stack<GameObject> navigationHistory = new Stack<GameObject>();

    public GameObject arCameraContainer;
    public GameObject defaultPanel;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (defaultPanel != null)
        {
            navigationHistory.Push(defaultPanel);
            defaultPanel.SetActive(true);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoBack();
        }
    }

    public void NavigateTo(GameObject newPanel)
    {
        if (navigationHistory.Count > 0 && navigationHistory.Peek() != null)
            navigationHistory.Peek().SetActive(false);

        newPanel.SetActive(true);
        navigationHistory.Push(newPanel);
    }

    public void EnableARMode(GameObject returnToPanel)
    {
        if (navigationHistory.Count > 0 && navigationHistory.Peek() != null)
            navigationHistory.Peek().SetActive(false);

        navigationHistory.Push(returnToPanel);
        arCameraContainer.SetActive(true);
    }

    public void PushCurrentPanel(GameObject currentPanel)
    {
        if (currentPanel != null)
            navigationHistory.Push(currentPanel);
    }

    public void GoBack()
    {
        if (arCameraContainer.activeSelf)
        {
            arCameraContainer.SetActive(false);
            if (navigationHistory.Count > 0)
            {
                navigationHistory.Pop();
                if (navigationHistory.Count > 0)
                    navigationHistory.Peek().SetActive(true);
            }
        }
        else if (navigationHistory.Count > 1)
        {
            GameObject currentPanel = navigationHistory.Pop();
            if (currentPanel != null)
                currentPanel.SetActive(false);

            if (navigationHistory.Peek() != null)
                navigationHistory.Peek().SetActive(true);
        }
        else
        {
            Application.Quit();
        }
    }
}