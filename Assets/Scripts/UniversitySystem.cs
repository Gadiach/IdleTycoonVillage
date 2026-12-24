using System.Collections.Generic;
using UnityEngine;

public class UniversitySystem : MonoBehaviour
{
    public static UniversitySystem Instance;

    private BuildingProductionController activeProduction;

    private const string BlueprintItemsPath = "BlueprintItems";

    private readonly Dictionary<BuildShopCategory, List<BlueprintItem>>
        blueprintItems = new(capacity: 2);

    public bool IsStudyInProgress => activeProduction != null && activeProduction.HasActiveStudy;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        InitializeCategories();
        Load();
    }

    private void InitializeCategories()
    {
        foreach (BuildShopCategory category in
                 System.Enum.GetValues(typeof(BuildShopCategory)))
        {
            blueprintItems[category] = new List<BlueprintItem>();
        }
    }

    private void Load()
    {
        BlueprintItem[] items =
            Resources.LoadAll<BlueprintItem>(BlueprintItemsPath);

        foreach (BlueprintItem item in items)
        {
            blueprintItems[item.BuildShopCategory].Add(item);
        }
    }

    public IReadOnlyList<BlueprintItem> GetBlueprintItems(
        BuildShopCategory category)
    {
        return blueprintItems[category];
    }

    public void RegisterProduction(BuildingProductionController production)
    {
        activeProduction = production;
    }

    public void StartStudy(BlueprintItem item)
    {
        Debug.Log("Study Button Clicked!");

        if (activeProduction == null)
        {
            Debug.Log("No active university production!");
            return;
        }

        Debug.Log("StartStudy");

        if (IsStudyInProgress)
            return;

        activeProduction.StartStudy(item);

        EventManager.Instance.QueueEvent(
            new BlueprintStudyStateChangedEvent()
        );
    }

    public void FinishStudy()
    {
        EventManager.Instance.QueueEvent(
            new BlueprintStudyStateChangedEvent()
        );
    }
}