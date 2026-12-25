using System.Collections.Generic;
using UnityEngine;

public abstract class GameEvent { }

public class CurrencyAddedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; private set; }
    public int Amount { get; private set; }

    public CurrencyAddedEvent(CurrencyType currencyType, int amount)
    {
        CurrencyType = currencyType;
        Amount = amount;
    }
}

public class OnAddCurrencyBtnClickedEvent : GameEvent
{
}

public class CurrencyVFXIconArrivedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; }
    public int DisplayedAmount { get; }

    public CurrencyVFXIconArrivedEvent(
        CurrencyType currencyType,
        int displayedAmount)
    {
        CurrencyType = currencyType;
        DisplayedAmount = displayedAmount;
    }
}

public class BuildShopOpenedEvent : GameEvent
{
}

public class MapTappedEvent : GameEvent
{
}

public class CurrencyShopOpenedEvent : GameEvent
{
}

public class BlueprintDropdownOpenedEvent : GameEvent
{
}

public class MissionProgressChangedEvent : GameEvent
{
    public MissionRuntime Mission { get; }

    public MissionProgressChangedEvent(MissionRuntime mission)
    {
        Mission = mission;
    }
}

public class ExperienceLimitReachedEvent : GameEvent
{
    public ExperienceType ExperienceType { get; }

    public ExperienceLimitReachedEvent(ExperienceType experienceType)
    {
        ExperienceType = experienceType;
    }
}

public class BlueprintStudyStateChangedEvent : GameEvent
{
}

public class ExperienceRewardClaimedEvent : GameEvent
{
    public ExperienceType ExperienceType { get; }
    public Vector3 SourcePosition { get; }

    public ExperienceRewardClaimedEvent(
        ExperienceType experienceType,
        Vector3 sourcePosition)
    {
        ExperienceType = experienceType;
        SourcePosition = sourcePosition;
    }
}

public class MissionClaimedEvent : GameEvent
{
    public MissionRuntime Mission { get; }

    public MissionClaimedEvent(MissionRuntime mission)
    {
        Mission = mission;
    }
}

public class BuildingUpgradedEvent : GameEvent
{
    public BuildingData Building { get; }

    public BuildingUpgradedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class MissionListChangedEvent : GameEvent
{
    public List<MissionRuntime> Missions { get; }

    public MissionListChangedEvent(List<MissionRuntime> missions)
    {
        Missions = missions;
    }
}

public class BlueprintRewardClaimedEvent : GameEvent
{
    public BlueprintItem Blueprint { get; }
    public Transform SourceTransform { get; }

    public BlueprintRewardClaimedEvent(
        BlueprintItem blueprint,
        Transform sourceTransform)
    {
        Blueprint = blueprint;
        SourceTransform = sourceTransform;
    }
}

public class MissionRewardClaimedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; private set; }
    public int Amount { get; private set; }
    public Vector3 SourcePosition { get; private set; }

    public MissionRewardClaimedEvent(CurrencyType currencyType, int amount,Vector3 sourcePosition)
    {
        CurrencyType = currencyType;
        Amount = amount;
        SourcePosition = sourcePosition;
    }
}

public class CurrencyShopRewardClaimedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; private set; }
    public int Amount { get; private set; }
    public Vector3 SourcePosition { get; private set; }

    public CurrencyShopRewardClaimedEvent(
        CurrencyType currencyType,
        int amount,
        Vector3 sourcePosition)
    {
        CurrencyType = currencyType;
        Amount = amount;
        SourcePosition = sourcePosition;
    }
}

public class BuildingIncomeCollectedEvent : GameEvent
{
    public Vector3 Position { get; }

    public BuildingIncomeCollectedEvent(Vector3 position)
    {
        Position = position;
    }
}

public class CurrencySpentEvent : GameEvent
{
    public CurrencyType CurrencyType { get; private set; }
    public int Amount { get; private set; }

    public CurrencySpentEvent(CurrencyType currencyType, int amount)
    {
        CurrencyType = currencyType;
        Amount = amount;
    }
}

public class CurrencyChangedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; private set; }

    public CurrencyChangedEvent(CurrencyType currencyType)
    {
        CurrencyType = currencyType;
    }
}

public class CurrencyShopAvailabilityChangedEvent : GameEvent
{
}

public class NotEnoughCurrencyEvent : GameEvent
{
    public int amount;
    public CurrencyType currencyType;

    public NotEnoughCurrencyEvent(int amount, CurrencyType currencyType)
    {
        this.amount = amount;
        this.currencyType = currencyType;
    }
}

public class BuildingTierOrRarityChangedEvent : GameEvent
{
    public BuildingData Building { get; private set; }

    public BuildingTierOrRarityChangedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class WorkerTierOrRarityChangedEvent : GameEvent
{
    public WorkerData Worker { get; private set; }

    public WorkerTierOrRarityChangedEvent(WorkerData worker)
    {
        Worker = worker;
    }
}

public class XPAddedEvent : GameEvent
{
    public int amount;

    public XPAddedEvent(int amount)
    {
        this.amount = amount;
    }
}

public class LevelChangedEvent : GameEvent
{
    public int newLvl;

    public LevelChangedEvent(int currLvl)
    {
        newLvl = currLvl;
    }
}

public class WorkerUpgradedEvent : GameEvent
{
    public WorkerData Worker { get; private set; }

    public WorkerUpgradedEvent(WorkerData worker)
    {
        Worker = worker;
    }
}

public class BuildingAutomationChangedEvent : GameEvent
{
    public BuildingData Building { get; private set; }
    public bool IsAutomated { get; private set; }

    public BuildingAutomationChangedEvent(BuildingData building, bool isAutomated)
    {
        Building = building;
        IsAutomated = isAutomated;
    }
}

public class BuildingPlacedEvent : GameEvent
{
    public BuildingData Building { get; private set; }

    public BuildingPlacedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class ShowMissionPanelEvent : GameEvent
{
}

public class CurrencyVFXCompletedEvent : GameEvent
{
    public CurrencyType CurrencyType { get; }

    public CurrencyVFXCompletedEvent(CurrencyType currencyType)
    {
        CurrencyType = currencyType;
    }
}

public class BuildingTierChangedEvent : GameEvent
{
    public BuildingData Building { get; }

    public BuildingTierChangedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class BuildingRarityChangedEvent : GameEvent
{
    public BuildingData Building { get; }

    public BuildingRarityChangedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class BlueprintStudyPanelOpenedEvent : GameEvent
{
    public BuildShopCategory Category { get; }

    public BlueprintStudyPanelOpenedEvent(BuildShopCategory category)
    {
        Category = category;
    }
}

public class BuildingClickedEvent : GameEvent
{
    public BuildingData Building { get; }

    public BuildingClickedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class ShopItemDragStartedEvent : GameEvent
{
    public BuildShopItem ShopItem { get; }

    public ShopItemDragStartedEvent(BuildShopItem shopItem)
    {
        ShopItem = shopItem;
    }
}

public class BuildingPanelClosedEvent : GameEvent
{
    public BuildingData Building { get; }

    public BuildingPanelClosedEvent(BuildingData building)
    {
        Building = building;
    }
}

public class WorkerAssignedToBuildingEvent : GameEvent
{
    public BuildingData Building { get; private set; }

    public WorkerData Worker { get; private set; }

    public WorkerAssignedToBuildingEvent(BuildingData building, WorkerData worker)
    {
        Building = building;
        Worker = worker;
    }
}



