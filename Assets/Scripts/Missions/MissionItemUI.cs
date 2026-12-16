using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MissionItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI missionNameText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button claimButton;
    [SerializeField] private TextMeshProUGUI claimRewardText; 
    [SerializeField] private RectTransform rewardIcon;
    [SerializeField] private Image claimButtonImage;
    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;
    [SerializeField] private Sprite experienceIcon;
    [SerializeField] private Image rewardIconImage;
    [SerializeField] private GameObject glareOnPearlEffectIcon;

    [SerializeField] private ProgressBarUI progressBar;

    private MissionRuntime mission;
    public MissionRuntime Mission => mission;

    [SerializeField] private ColorDatabase colorDatabase;


    public void Initialize(MissionRuntime missionRuntime, Sprite missionIcon)
    {
        mission = missionRuntime;

        UpdateRewardIcon();

        missionNameText.text = mission.Data.missionName;
        iconImage.sprite = missionIcon;

        progressText.text = mission.ProgressText;

        progressBar.SetProgress(mission.ProgressPercentage, false);
        progressBar.SetColor(ColorCategory.ClaimRewardColor);

        claimButton.transform.localScale = Vector3.one;

        if (mission.CanClaim)
        {
            ShowClaimButton();
        }
        else
        {
            claimButton.gameObject.SetActive(false);
        }

        claimRewardText.text = mission.IsExperienceReward ? mission.Data.experienceReward.ToString() : mission.Data.rewardAmount.ToString();
    }

    private void OnEnable()
    {
        EventManager.Instance.AddListener<MissionProgressChangedEvent>(OnMissionProgressChanged);
        claimButton.onClick.AddListener(OnClaimButtonClicked);
        EventManager.Instance.AddListener<BuildingPlacedEvent>(OnRequirementsChanged);
        EventManager.Instance.AddListener<WorkerAssignedToBuildingEvent>(OnRequirementsChanged);
        EventManager.Instance.AddListener<ExperienceLimitReachedEvent>(
    OnExperienceLimitReached);
        EventManager.Instance.AddListener<BuildingTierOrRarityChangedEvent>(
    OnBuildingRarityChanged);
        EventManager.Instance.AddListener<WorkerTierOrRarityChangedEvent>(
    OnWorkerRarityChanged);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        claimButton.transform.DOKill();
        claimButton.onClick.RemoveListener(OnClaimButtonClicked);

        EventManager.Instance.RemoveListener<MissionProgressChangedEvent>(OnMissionProgressChanged);

        EventManager.Instance.RemoveListener<BuildingPlacedEvent>(OnRequirementsChanged);
        EventManager.Instance.RemoveListener<WorkerAssignedToBuildingEvent>(OnRequirementsChanged);
        EventManager.Instance.RemoveListener<ExperienceLimitReachedEvent>(
    OnExperienceLimitReached);
        EventManager.Instance.RemoveListener<BuildingTierOrRarityChangedEvent>(
    OnBuildingRarityChanged);
        EventManager.Instance.RemoveListener<WorkerTierOrRarityChangedEvent>(
    OnWorkerRarityChanged);
    }

    private void OnRequirementsChanged(BuildingPlacedEvent info)
    {
        RefreshClaimButtonColor();
    }

    private void OnRequirementsChanged(WorkerAssignedToBuildingEvent info)
    {
        RefreshClaimButtonColor();
    }

    private void RefreshClaimButtonColor()
    {
        if (mission == null || !mission.CanClaim)
            return;

        ColorCategory colorCategory = CanReceiveReward()
            ? ColorCategory.ClaimRewardColor
            : ColorCategory.NeedActionForGettingRewardColor;

        claimButtonImage.color = colorDatabase.GetColor(colorCategory);
    }

    private void OnExperienceLimitReached(ExperienceLimitReachedEvent info)
    {
        if (mission == null || !mission.IsExperienceReward)
            return;

        if (mission.Data.experienceType != info.ExperienceType)
            return;

        UpdateRewardIcon();
        RefreshClaimButtonColor();
    }

    private void OnBuildingRarityChanged(BuildingTierOrRarityChangedEvent info)
    {
        if (mission == null || !mission.IsExperienceReward)
            return;

        if (info.Building.BusinessType != BusinessType.University)
            return;

        UpdateRewardIcon();
        RefreshClaimButtonColor();
    }

    private void OnWorkerRarityChanged(WorkerTierOrRarityChangedEvent info)
    {
        if (mission == null || !mission.IsExperienceReward)
            return;

        if (info.Worker.BusinessType != BusinessType.University)
            return;

        UpdateRewardIcon();
        RefreshClaimButtonColor();
    }

    private void UpdateRewardIcon()
    {
        bool isExperience = mission.IsExperienceReward;

        glareOnPearlEffectIcon.SetActive(isExperience);

        rewardIconImage.sprite = isExperience
            ? experienceIcon
            : currencyIconDatabase.GetIcon(mission.Data.rewardCurrencyCategory);

        rewardIconImage.color = Color.white;

        if (!isExperience)
            return;

        Rarities rarity = Rarities.Primitive;

        if (mission.Data.experienceType == ExperienceType.ForBuilding)
        {
            BuildingData university =
                EntityRegistry.Instance.GetBuilding(BusinessType.University);

            if (university != null)
            {
                rarity = university.CanUpgradeRarityWithXP
                    ? university.NextRarity
                    : university.CurrentRarity;
            }
        }
        else if (mission.Data.experienceType == ExperienceType.ForWorker)
        {
            WorkerData worker =
                EntityRegistry.Instance.GetWorker(BusinessType.University);

            if (worker != null)
            {
                rarity = worker.CanUpgradeRarityWithXP
                    ? worker.NextRarity
                    : worker.CurrentRarity;
            }
        }

        rewardIconImage.color = colorDatabase.GetColor(
            RaritySystem.GetColorCategory(rarity)
        );
    }

    private bool CanReceiveReward()
    {
        if (!mission.IsExperienceReward)
            return true;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
            return false;

        if (mission.Data.experienceType == ExperienceType.ForBuilding)
            return !university.CanUpgradeRarityWithXP;

        WorkerData worker =
            EntityRegistry.Instance.GetWorker(BusinessType.University);

        if (worker == null)
            return false;

        return !worker.CanUpgradeRarityWithXP;
    }

    private void OnClaimButtonClicked()
    {
        if (!mission.TryClaimReward())
            return;

        if (mission.IsExperienceReward)
        {
            EventManager.Instance.QueueEvent(
                new ExperienceRewardClaimedEvent(
                mission.Data.experienceType,
                rewardIcon.position
                )
            );
        }
        else
        {
            EventManager.Instance.QueueEvent(
                new MissionRewardClaimedEvent(
                    mission.Data.rewardCurrency,
                    mission.Data.rewardAmount,
                    rewardIcon.position
                )
            );
        }

        claimButton.transform.DOKill();
        claimButton.gameObject.SetActive(false);
    }

    private void OnMissionProgressChanged(MissionProgressChangedEvent info)
    {
        if (info.Mission != mission)
            return;

        UpdateProgressText(info.Mission);
    }

    private void ShowClaimButton()
    {
        RefreshClaimButtonColor();

        claimButton.gameObject.SetActive(true);

        claimButton.transform.DOKill();
        claimButton.transform.localScale = Vector3.one;

        claimButton.transform
            .DOScale(1.04f, 0.7f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    private bool IsExperienceUpgradeRequired()
    {
        if (mission == null || !mission.IsExperienceReward)
            return false;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
            return false;

        if (mission.Data.experienceType == ExperienceType.ForBuilding)
            return university.CanUpgradeRarityWithXP;

        WorkerData worker =
            EntityRegistry.Instance.GetWorker(BusinessType.University);

        return worker != null && worker.CanUpgradeRarityWithXP;
    }

    private void UpdateProgressText(MissionRuntime missionRuntime)
    {
        progressText.text = missionRuntime.ProgressText;

        progressBar.SetProgress(
            missionRuntime.ProgressPercentage,
            true,
            () =>
            {
                if (missionRuntime.CanClaim)
                {
                    ShowClaimButton();
                }
            }
        );
    }
}