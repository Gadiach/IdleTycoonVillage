using System;
using UnityEngine;

public class BuildingData : MonoBehaviour
{
    #region Definition Data

    [Header("Definition Data")]
    public CurrencyType LevelUpgradeCurrency;
    public BuildShopCategory ShopCategory;
    public BusinessType BusinessType;
    public Sprite Icon;
    public int PurchasePrice;
    
    [SerializeField] private int baseUpgradePrice = 5;
    [SerializeField] private int baseIncomePerCycle = 5;
    [SerializeField] private int workerLevelNeededForAutomation = 5;

    #endregion

    #region Serialized Fields

    [SerializeField] private ProgressionConfig progressionConfig;
    [SerializeField] private EconomyProgressionConfig economyConfig;
    [SerializeField] private UpgradeCostConfig upgradeCostConfig;

    [SerializeField] private bool startProductionOnPlace = true;
    [SerializeField] private ProgressionType progressionType = ProgressionType.Standard;
    [SerializeField] private ExperienceConfig experienceConfig;

    public ProgressionType ProgressionType => progressionType;

    #endregion

    #region Runtime State

    public int CurrentLevel { get; private set; } = 1;
    public bool IsAutomated { get; private set; }
    public int TotalIncomeCircles { get; private set; }
    public Rarities CurrentRarity { get; private set; } = Rarities.Primitive;
    public Tiers CurrentTier { get; private set; } = Tiers.Tier1;
    public BuildingPlaceable Placeable { get; private set; }
    public int CurrentXP { get; private set; }

    #endregion

    #region Calculated Properties

    public bool IsMaxProgression => CurrentRarity == Rarities.Futuristic && CurrentTier == Tiers.Tier5;
    public bool IsMaxLevel => CurrentLevel >= CurrentProgressionMaxLevel;

    public bool IsMaxRarity => CurrentRarity == Rarities.Futuristic;

    public int RequiredXP =>
        progressionType == ProgressionType.Experience && !IsMaxRarity
            ? experienceConfig.GetRequiredXP(CurrentRarity, false)
            : 0;

    public bool CanUpgradeRarityWithXP =>
        progressionType == ProgressionType.Experience &&
        !IsMaxRarity &&
        RequiredXP > 0 &&
        CurrentXP >= RequiredXP;

    public float ExperienceProgress =>
        RequiredXP > 0
            ? Mathf.Clamp01((float)CurrentXP / RequiredXP)
            : 0f;

    public CurrencyType TierOrRarityUpgradeCurrency
    {
        get
        {
            if (CurrentTier == Tiers.Tier5)
            {
                return CurrencyHelper.GetBuildingBlueprintCurrency(NextRarity);
            }

            return CurrencyHelper.GetBuildingBlueprintCurrency(CurrentRarity);
        }
    }

    public int PriceToUpgradeTierOrRarity => CurrentTier == Tiers.Tier5 ? 1 : (int)NextTier;
    public int PriceToUpgradeLevel => Mathf.RoundToInt(baseUpgradePrice * Mathf.Pow(upgradeCostConfig.buildingUpgradeMultiplier, CurrentLevel - 1));

    public bool HasEnoughCurrencyForTierOrRarityUpgrade => CurrencySystem.Instance.HasEnoughCurrency(TierOrRarityUpgradeCurrency,PriceToUpgradeTierOrRarity);
    public bool HasEnoughCurrencyForLevelUpgrade => CurrencySystem.Instance.HasEnoughCurrency(LevelUpgradeCurrency,PriceToUpgradeLevel);

    public int IncomePerCycle => CalculateIncome(CurrentLevel);

    public int LastIncomeIncrease { get; private set; }

    private int CalculateIncome(int level)
    {
        return baseIncomePerCycle * level;
    }

    public bool CanUpgradeTierOrRarity =>
    progressionType == ProgressionType.Standard &&
    !IsMaxProgression &&
    HasEnoughCurrencyForTierOrRarityUpgrade;

    public bool CanUpgradeLevel =>
     progressionType == ProgressionType.Standard &&
     !IsMaxLevel &&
     HasEnoughCurrencyForLevelUpgrade;

    public int CurrentProgressionMaxIncome
    {
        get
        {
            float currentRarityMultiplier = economyConfig.GetRarityIncomeMultiplier(CurrentRarity);

            float currentTierMultiplier = economyConfig.GetTierIncomeMultiplier(CurrentTier);

            return Mathf.RoundToInt(baseIncomePerCycle * CurrentProgressionMaxLevel * currentRarityMultiplier * currentTierMultiplier);
        }
    }

    public int NextProgressionMaxIncome
    {
        get
        {
            float nextRarityMultiplier = economyConfig.GetRarityIncomeMultiplier(NextProgressionRarity);

            float nextTierMultiplier = economyConfig.GetTierIncomeMultiplier(NextProgressionTier);

            int nextRarityMaxLevel = progressionConfig.GetBuildingRarityMaxLevel(NextProgressionRarity);

            int nextTierLevelBonus = progressionConfig.GetBuildingTierLevelBonus(NextProgressionTier);

            int nextMaxLevel = nextRarityMaxLevel + nextTierLevelBonus;

            return Mathf.RoundToInt(baseIncomePerCycle * nextMaxLevel * nextRarityMultiplier * nextTierMultiplier);
        }
    }

    public int TotalIncome => IncomePerCycle * TotalIncomeCircles;
    
    public bool StartProductionOnPlace => startProductionOnPlace;
    public int LevelOfWorkerNeededForAutomation => workerLevelNeededForAutomation;

    public Tiers NextTier
    {
        get
        {
            if (CurrentTier < Tiers.Tier5)
                return (Tiers)((int)CurrentTier + 1);

            return Tiers.Tier1;
        }
    }

    public Rarities NextRarity
    {
        get
        {
            int current = (int)CurrentRarity;
            int max = Enum.GetValues(typeof(Rarities)).Length - 1;

            if (current < max)
                return (Rarities)(current + 1);

            return CurrentRarity;
        }
    }

    #endregion


    public void SetPlaceable(BuildingPlaceable placeable)
    {
        Placeable = placeable;
    }

    public void Initialize(BuildShopItem item)
    {
        PurchasePrice = item.PurchasePrice;
        LevelUpgradeCurrency = item.CurrencyType;
        ShopCategory = item.BuildShopCategory;
        Icon = item.Icon;
    }

    public StarDisplayInfo GetStarDisplayInfo()
    {
        return new StarDisplayInfo
        {
            CurrentTier = CurrentTier,
            NextTierValue = NextTier,
            CurrentRarity = CurrentRarity,
            NextRarity = NextRarity
        };
    }

    public void UpgradeTierOrRarity()
    {
        if (!CanUpgradeTierOrRarity)
            return;

        CurrencySystem.Instance.SpendCurrency(
            TierOrRarityUpgradeCurrency,
            PriceToUpgradeTierOrRarity
        );

        ApplyTierOrRarityUpgrade();

        EventManager.Instance.QueueEvent(
            new BuildingTierOrRarityChangedEvent(this)
        );
    }

    private void ApplyTierOrRarityUpgrade()
    {
        if (CurrentTier < Tiers.Tier5)
        {
            CurrentTier = NextTier;

            EventManager.Instance.QueueEvent(
                new BuildingTierChangedEvent(this)
            );

            return;
        }

        CurrentTier = Tiers.Tier1;
        CurrentRarity = NextRarity;

        EventManager.Instance.QueueEvent(
            new BuildingRarityChangedEvent(this)
        );
    }



    public void AddExperience(int amount)
    {
        if (progressionType != ProgressionType.Experience ||
            amount <= 0 ||
            IsMaxRarity)
            return;

        bool wasReady = CanUpgradeRarityWithXP;

        CurrentXP += amount;

        if (!wasReady && CanUpgradeRarityWithXP)
        {
            EventManager.Instance.QueueEvent(
                new ExperienceLimitReachedEvent(ExperienceType.ForBuilding)
            );
        }
    }

    public bool TryUpgradeRarityWithXP()
    {
        if (!CanUpgradeRarityWithXP)
            return false;

        CurrentXP -= RequiredXP;

        CurrentRarity = NextRarity;

        EventManager.Instance.QueueEvent(
            new BuildingRarityChangedEvent(this)
        );

        EventManager.Instance.QueueEvent(
            new BuildingTierOrRarityChangedEvent(this)
        );

        return true;
    }

    public int CurrentProgressionMaxLevel
    {
        get
        {
            int baseMax = progressionConfig.GetBuildingRarityMaxLevel(CurrentRarity);
            int tierBonus = progressionConfig.GetBuildingTierLevelBonus(CurrentTier);
            return baseMax + tierBonus;
        }
    }

    public Rarities NextProgressionRarity => CurrentTier == Tiers.Tier5 ? NextRarity : CurrentRarity;

    public Tiers NextProgressionTier => CurrentTier == Tiers.Tier5 ? Tiers.Tier1 : NextTier;

    public int NextProgressionMaxLevel
    {
        get
        {
            int maxTier = (int)Tiers.Tier5;

            Rarities targetRarity;
            Tiers targetTier;

            if ((int)CurrentTier < maxTier)
            {
                targetRarity = CurrentRarity;
                targetTier = NextTier;
            }
            else
            {
                targetRarity = NextRarity;
                targetTier = Tiers.Tier1;
            }

            int baseMax = progressionConfig.GetBuildingRarityMaxLevel(targetRarity);
            int tierBonus = progressionConfig.GetBuildingTierLevelBonus(targetTier);

            return baseMax + tierBonus;
        }
    }

    public void CollectIncome()
    {
        CurrencySystem.Instance.AddCurrency(CurrencyType.Coins,TotalIncome);

        ResetTotalIncomeCircles();
    }

    public void UpgradeBuildingLvl()
    {
        if (!CanUpgradeLevel)
            return;

        int previousIncome = IncomePerCycle;

        CurrencySystem.Instance.SpendCurrency(LevelUpgradeCurrency,PriceToUpgradeLevel);

        CurrentLevel++;

        LastIncomeIncrease = IncomePerCycle - previousIncome;

        EventManager.Instance.QueueEvent(new BuildingUpgradedEvent(this));
    }

    public void CheckAutomationState()
    {
        bool newState = false;

        if (Placeable != null && Placeable.HasWorker())
        {
            WorkerData worker = Placeable.GetAssignedWorker();
            newState = worker.CurrentLevel >= LevelOfWorkerNeededForAutomation;
        }

        if (IsAutomated != newState)
        {
            IsAutomated = newState;
            EventManager.Instance.QueueEvent(new BuildingAutomationChangedEvent(this, IsAutomated));
        }
    }

    public void AddIncomeCircle()
    {
        TotalIncomeCircles++;
    }

    public void ResetTotalIncomeCircles()
    {
        TotalIncomeCircles = 0;
    }
}

