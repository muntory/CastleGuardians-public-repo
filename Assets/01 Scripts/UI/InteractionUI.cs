using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI instance { get; private set; }

    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private Button buildButton;
    [SerializeField] private Button cancelButton;
    
    private ConstructureSeed currentSeed;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        interactionPanel.SetActive(false);

        buildButton.onClick.AddListener(OnClick_Build);
        cancelButton.onClick.AddListener(OnClick_Cancel);
    }

    public void ShowPanel(ConstructureSeed seed)
    {
        currentSeed = seed;
        interactionPanel.SetActive(true);
    }

    public void HidePanel()
    {
        currentSeed = null;
        interactionPanel.SetActive(false);
    }

    private void OnClick_Build()
    {
        if (currentSeed != null)
        {
            currentSeed.StartConstructionProcess();
        }

        HidePanel();
    }

    private void OnClick_Cancel()
    {
        HidePanel();
    }
}
