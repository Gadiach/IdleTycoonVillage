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

    public bool ClaimReward()
    {
        if (!CanClaim)
            return false;

        BuildingData university = null;
        WorkerData universityWorker = null;

        if (Data.NeedExperience && Data.experienceReward > 0)
        {
            switch (Data.missionType)
            {
                case MissionType.UpgradeBuilding:
                case MissionType.UpgradeWorker:

                    university = EntityRegistry.Instance.GetBuilding(
                        BusinessType.University
                    );

                    if (university == null)
                        return false;

                    if (Data.missionType == MissionType.UpgradeWorker)
                    {
                        universityWorker = university.Placeable != null
                            ? university.Placeable.GetAssignedWorker()
                            : null;

                        if (universityWorker == null)
                            return false;
                    }

                    break;
            }
        }

        Claimed = true;

        if (Data.rewardAmount > 0)
        {
            CurrencySystem.Instance.AddCurrency(
                Data.rewardCurrency,
                Data.rewardAmount
            );
        }

        if (Data.NeedExperience && Data.experienceReward > 0)
        {
            switch (Data.missionType)
            {
                case MissionType.UpgradeBuilding:
                    university.AddExperience(Data.experienceReward);
                    break;

                case MissionType.UpgradeWorker:
                    universityWorker.AddExperience(Data.experienceReward);
                    break;
            }
        }

        EventManager.Instance.QueueEvent(
            new MissionClaimedEvent(this)
        );

        return true;
    }
}