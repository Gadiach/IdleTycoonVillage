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

    [SerializeField] private ProgressBarUI progressBar;

    private MissionRuntime mission;
    public MissionRuntime Mission => mission;

    [SerializeField] private ColorDatabase colorDatabase;


    public void Initialize(MissionRuntime missionRuntime, Sprite missionIcon)
    {
        mission = missionRuntime;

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

    private bool CanReceiveReward()
    {
        if (!mission.IsExperienceReward)
            return true;

        if (mission.Data.missionType != MissionType.UpgradeBuilding &&
            mission.Data.missionType != MissionType.UpgradeWorker)
            return true;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
            return false;

        if (mission.Data.missionType == MissionType.UpgradeWorker)
        {
            return university.Placeable != null &&
                   university.Placeable.HasWorker();
        }

        return true;
    }

    private void OnClaimButtonClicked()
    {
        if (!mission.TryClaimReward())
            return;

        if (mission.IsExperienceReward)
        {
            EventManager.Instance.QueueEvent(
                new ExperienceRewardClaimedEvent(
                    mission.Data.missionType,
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
        ColorCategory colorCategory = CanReceiveReward()
            ? ColorCategory.ClaimRewardColor
            : ColorCategory.NeedActionForGettingRewardColor;

        claimButtonImage.color = colorDatabase.GetColor(colorCategory);

        claimButton.gameObject.SetActive(true);

        claimButton.transform.DOKill();
        claimButton.transform.localScale = Vector3.one;

        claimButton.transform
            .DOScale(1.04f, 0.7f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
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