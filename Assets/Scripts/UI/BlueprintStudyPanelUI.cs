using System.Collections.Generic;
using UnityEngine;

public class BlueprintStudyPanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BlueprintStudyItemUI blueprintStudyItemPrefab;
    [SerializeField] private Transform BPItemsContainer;

    private readonly List<BlueprintStudyItemUI> spawnedItems = new();

    public void Initialize(List<BlueprintItem> items)
    {
        ClearItems();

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

    public void RefreshItems()
    {
        foreach (BlueprintStudyItemUI itemUI in spawnedItems)
        {
            itemUI.UpdateOwnedAmount();
            itemUI.UpdateStudyButtonState();
        }
    }

    public void UpdateCurrency(CurrencyType currencyType)
    {
        foreach (BlueprintStudyItemUI itemUI in spawnedItems)
        {
            if (itemUI.IsUsingCurrency(currencyType))
                itemUI.UpdateOwnedAmount();
        }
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