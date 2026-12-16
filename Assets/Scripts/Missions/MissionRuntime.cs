using UnityEngine;

public class MissionRuntime
{
    public MissionData Data { get; }

    public int Progress { get; private set; }
    public int TargetValue { get; private set; }

    public bool Claimed { get; private set; }

    public bool Completed => Progress >= TargetValue;

    public bool CanClaim => Completed && !Claimed;

    public int RemainingProgress => TargetValue - Progress;
    public bool IsExperienceReward => Data.rewardType == RewardType.Experience;

    public float ProgressPercentage =>
        TargetValue > 0
            ? Mathf.Clamp01((float)Progress / TargetValue)
            : 0f;

    public string ProgressText => $"{Progress}/{TargetValue}";

    public MissionRuntime(MissionData data)
    {
        Data = data;
        TargetValue = data.targetValue;
    }

    public void AddProgress(int amount)
    {
        if (Completed)
            return;

        Progress += amount;

        Progress = Mathf.Min(Progress, TargetValue);
    }

    public void SetProgress(int progress)
    {
        Progress = Mathf.Min(progress, TargetValue);
    }

    public void SetTargetValue(int targetValue)
    {
        TargetValue = targetValue;
    }

    private bool HasUniversity()
    {
        return EntityRegistry.Instance.GetBuilding(BusinessType.University) != null;
    }

    private bool HasUniversityWorker()
    {
        return EntityRegistry.Instance.GetWorker(BusinessType.University) != null;
    }

    private void GiveExperienceReward()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (Data.experienceType == ExperienceType.ForBuilding)
        {
            university.AddExperience(Data.experienceReward);
        }
        else if (Data.experienceType == ExperienceType.ForWorker)
        {
            WorkerData worker = university.Placeable.GetAssignedWorker();
            worker.AddExperience(Data.experienceReward);
        }
    }

    private void GiveCurrencyReward()
    {
        if (Data.rewardAmount <= 0)
            return;

        CurrencySystem.Instance.AddCurrency(
            Data.rewardCurrency,
            Data.rewardAmount
        );
    }

    private void OpenAndHighlightUniversityItemInBuildShop()
    {
        BuildShopSystem.Instance.OpenBuildShop(BuildShopCategory.Buildings);

        BuildShopItemUI targetItem =
            BuildShopSystem.Instance.GetBuildingItem(BusinessType.University);

        TutorialHighlightSystem.Instance.Highlight(
            targetItem.IconAndArrow
        );

        BuildShopSystem.Instance.ScrollUp(1f);
    }

    private void OpenAndHighlightUniversityWorkerItemInBuildShop()
    {
        BuildShopSystem.Instance.OpenBuildShop(BuildShopCategory.Workers);

        BuildShopItemUI targetItem = BuildShopSystem.Instance.GetWorkerItem(BusinessType.University);

        TutorialHighlightSystem.Instance.Highlight(targetItem.IconAndArrow);
    }


    private bool TryGiveExperienceReward()
    {
        if (!IsExperienceReward)
            return true;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
        {
            OpenAndHighlightUniversityItemInBuildShop();
            return false;
        }

        if (Data.experienceType == ExperienceType.ForBuilding)
        {
            if (university.CanUpgradeRarityWithXP)
            {
                UniversityUI.Instance.OpenAndHighlightUpgradeButton(
                    ExperienceType.ForBuilding
                );

                return false;
            }
        }
        else if (Data.experienceType == ExperienceType.ForWorker)
        {
            WorkerData worker =
                EntityRegistry.Instance.GetWorker(BusinessType.University);

            if (worker == null)
            {
                OpenAndHighlightUniversityWorkerItemInBuildShop();
                return false;
            }

            if (worker.CanUpgradeRarityWithXP)
            {
                UniversityUI.Instance.OpenAndHighlightUpgradeButton(
                    ExperienceType.ForWorker
                );

                return false;
            }
        }

        GiveExperienceReward();
        return true;
    }

    public bool TryClaimReward()
    {
        if (!CanClaim)
            return false;

        if (IsExperienceReward)
        {
            if (!TryGiveExperienceReward())
                return false;
        }
        else
        {
            GiveCurrencyReward();
        }

        Claimed = true;

        EventManager.Instance.QueueEvent(
            new MissionClaimedEvent(this)
        );

        return true;
    }
}