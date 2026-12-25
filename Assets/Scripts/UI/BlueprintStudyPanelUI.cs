using System.Collections.Generic;
using UnityEngine;

public class BlueprintStudyPanelUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform BPItemsContainer;

    [Header("Blueprints")]
    [SerializeField] private BlueprintStudyItemUI blueprintStudyItemPrefab;

    private readonly List<BlueprintStudyItemUI> spawnedItems = new();

    private void Awake()
    {
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        EventManager.Instance.AddListener<BlueprintStudyPanelOpenedEvent>(
            OnOpenPanel
        );
        
        EventManager.Instance.AddListener<CurrencyShopOpenedEvent>(OnCurrencyShopOpened);

        EventManager.Instance.AddListener<CurrencyChangedEvent>(
            OnCurrencyChanged
        );

        EventManager.Instance.AddListener<BlueprintStudyStateChangedEvent>(
    OnBlueprintStudyStateChanged
);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<BlueprintStudyPanelOpenedEvent>(
            OnOpenPanel
        );

        EventManager.Instance.RemoveListener<CurrencyShopOpenedEvent>(OnCurrencyShopOpened);

        EventManager.Instance.RemoveListener<CurrencyChangedEvent>(
            OnCurrencyChanged
        );

        EventManager.Instance.RemoveListener<BlueprintStudyStateChangedEvent>(
    OnBlueprintStudyStateChanged
);
    }

    private void OnOpenPanel(BlueprintStudyPanelOpenedEvent eventData)
    {
        CreateItems(eventData.Category);
        panel.SetActive(true);
    }

    private void OnCurrencyShopOpened(CurrencyShopOpenedEvent eventData)
    {
        ClosePanel();
    }

    private void OnBlueprintStudyStateChanged(
    BlueprintStudyStateChangedEvent eventData)
    {
        RefreshItems();
    }

    private void CreateItems(BuildShopCategory category)
    {
        ClearItems();

        var items = UniversitySystem.Instance.GetBlueprintItems(category);

        foreach (BlueprintItem item in items)
        {
            BlueprintStudyItemUI itemUI = Instantiate(
                blueprintStudyItemPrefab,
                BPItemsContainer
            );

            itemUI.Initialize(item);
            spawnedItems.Add(itemUI);
        }
    }

    private void OnCurrencyChanged(CurrencyChangedEvent eventData)
    {
        foreach (BlueprintStudyItemUI itemUI in spawnedItems)
        {
            if (itemUI != null &&
                itemUI.IsUsingCurrency(eventData.CurrencyType))
            {
                itemUI.RefreshUI();
            }
        }
    }

    public void RefreshItems()
    {
        foreach (BlueprintStudyItemUI itemUI in spawnedItems)
        {
            if (itemUI != null)
            {
                itemUI.RefreshUI();
            }
        }
    }

    public void ClosePanel()
    {
        panel.SetActive(false);
    }

    private void ClearItems()
    {
        foreach (BlueprintStudyItemUI itemUI in spawnedItems)
        {
            if (itemUI != null)
            {
                itemUI.gameObject.SetActive(false);
                Destroy(itemUI.gameObject);
            }
        }

        spawnedItems.Clear();
    }
}