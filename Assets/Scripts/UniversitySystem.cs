using System.Collections.Generic;
using UnityEngine;

public class UniversitySystem : MonoBehaviour
{
    public static UniversitySystem Instance;

    private BuildingProductionController activeProduction;

    private const string BlueprintItemsPath = "BlueprintItems";

    public BlueprintItem CurrentBlueprint => activeProduction?.CurrentBlueprint;

    private readonly Dictionary<BuildShopCategory, List<BlueprintItem>>
        blueprintItems = new(capacity: 2);

    public bool IsRewardReady =>
    activeProduction != null &&
    activeProduction.HasActiveStudy &&
    activeProduction.IsRewardReady;

    public double StudySecondsLeft =>
    activeProduction != null
        ? activeProduction.StudySecondsLeft
        : 0;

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

    public void ClaimReward()
    {
        if (!IsRewardReady)
            return;

        activeProduction.CollectReward();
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
        if (activeProduction == null || IsStudyInProgress)
            return;

        if (!activeProduction.StartStudy(item))
            return;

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