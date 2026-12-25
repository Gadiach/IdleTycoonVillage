using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UniversityUI : MonoBehaviour
{
    public static UniversityUI Instance;

    [SerializeField] private GameObject universityPanel;
    [SerializeField] private GameObject blackBackground;

    [SerializeField] private ColorDatabase colorDatabase;

    [Header("University Building Icon")]
    [SerializeField] private BuildingIconDatabase buildingIconDatabase;
    [SerializeField] private Image universityBuildingImage;

    [Header("Worker Icon")]
    [SerializeField] private WorkerIconDatabase workerIconDatabase;
    [SerializeField] private Image universityWorkerImage;

    [Header("Worker UI")]
    [SerializeField] private GameObject OpenWorkerBPPanelButton;
    [SerializeField] private GameObject AddWorkerBtn;

    [Header("Building Blueprint Button")]
    [SerializeField] private Button AddBuildingBPButton;
    [SerializeField] private Sprite addBuildingBPButtonActiveSprite;
    [SerializeField] private Sprite addBuildingBPButtonInactiveSprite;
    [SerializeField] private Image buildingBlueprintIcon;

    [Header("Building Progression")]
    [SerializeField] private ProgressBarUI buildingExperienceBar;
    private int lastDisplayedBuildingXP;
    [SerializeField] private TextMeshProUGUI buildingExperienceText;

    [Header("Worker Progression")]
    [SerializeField] private ProgressBarUI workerExperienceBar;
    private int lastDisplayedWorkerXP;
    [SerializeField] private TextMeshProUGUI workerExperienceText;

    [Header("Experience Upgrade Buttons")]
    [SerializeField] private Button upgradeRarityOfUniversityButton;
    [SerializeField] private Button upgradeRarityOfWorkerButton;

    private bool universityUpgradeButtonShown;
    private bool workerUpgradeButtonShown;
    private ExperienceType? pendingUpgradeHighlight;

    private void Awake()
    {
        Instance = this;

        universityPanel.SetActive(false);
        blackBackground.SetActive(false);
    }

    private void OnEnable()
    {
        upgradeRarityOfUniversityButton.onClick.AddListener(
            OnUpgradeUniversityButtonClicked);

        upgradeRarityOfWorkerButton.onClick.AddListener(
            OnUpgradeWorkerButtonClicked);

        EventManager.Instance.AddListener<BuildingRarityChangedEvent>(
            OnBuildingRarityChanged);

        EventManager.Instance.AddListener<CurrencyShopOpenedEvent>(OnCurrencyShopOpened);
    }

    private void OnDisable()
    {
        upgradeRarityOfUniversityButton.onClick.RemoveListener(
            OnUpgradeUniversityButtonClicked);

        upgradeRarityOfWorkerButton.onClick.RemoveListener(
            OnUpgradeWorkerButtonClicked);

        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<BuildingRarityChangedEvent>(
            OnBuildingRarityChanged);

        EventManager.Instance.RemoveListener<CurrencyShopOpenedEvent>(OnCurrencyShopOpened);
    }

    private void UpdateExperienceBars()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
            return;

        UpdateBuildingExperienceBar(university);

        WorkerData worker = university.Placeable?.GetAssignedWorker();

        if (worker != null)
        {
            UpdateWorkerExperienceBar(worker);
        }
        else
        {
            workerExperienceBar.SetProgress(0f, false);
        }
    }

    private void OnCurrencyShopOpened(CurrencyShopOpenedEvent eventData)
    {
        CloseUniversityPanel();
    }

    private void UpdateBuildingExperienceBar(BuildingData university)
    {
        buildingExperienceBar.SetColor(
            RaritySystem.GetColorCategory(university.CurrentRarity)
        );

        buildingExperienceText.text =
            $"{university.CurrentXP}/{university.RequiredXP}";

        float previousProgress = university.RequiredXP > 0
            ? Mathf.Clamp01(
                (float)lastDisplayedBuildingXP / university.RequiredXP)
            : 0f;

        float currentProgress = university.ExperienceProgress;

        buildingExperienceBar.SetProgress(previousProgress, false);

        buildingExperienceBar.SetProgress(
            currentProgress,
            true,
            () =>
            {
                lastDisplayedBuildingXP = university.CurrentXP;

                if (university.CanUpgradeRarityWithXP)
                {
                    universityUpgradeButtonShown = true;
                    upgradeRarityOfUniversityButton.gameObject.SetActive(true);

                    if (pendingUpgradeHighlight == ExperienceType.ForBuilding)
                    {
                        PlayUpgradeButtonBump(upgradeRarityOfUniversityButton);
                        pendingUpgradeHighlight = null;
                    }
                }
            },
            0.15f
        );
    }

    private void UpdateWorkerExperienceBar(WorkerData worker)
    {
        workerExperienceBar.SetColor(
            RaritySystem.GetColorCategory(worker.CurrentRarity)
        );

        workerExperienceText.text =
            $"{worker.CurrentXP}/{worker.RequiredXP}";

        float previousProgress = worker.RequiredXP > 0
            ? Mathf.Clamp01(
                (float)lastDisplayedWorkerXP / worker.RequiredXP)
            : 0f;

        float currentProgress = worker.ExperienceProgress;

        workerExperienceBar.SetProgress(previousProgress, false);

        workerExperienceBar.SetProgress(
            currentProgress,
            true,
            () =>
            {
                lastDisplayedWorkerXP = worker.CurrentXP;

                if (worker.CanUpgradeRarityWithXP)
                {
                    workerUpgradeButtonShown = true;
                    upgradeRarityOfWorkerButton.gameObject.SetActive(true);

                    if (pendingUpgradeHighlight == ExperienceType.ForWorker)
                    {
                        PlayUpgradeButtonBump(upgradeRarityOfWorkerButton);
                        pendingUpgradeHighlight = null;
                    }
                }
            },
            0.25f
        );
    }

    private void UpdateBlueprintIconColor(Image icon, bool isActive)
    {
        icon.color = colorDatabase.GetColor(
            isActive
                ? ColorCategory.ActiveUpgradeColor
                : ColorCategory.InactiveUpgradeColor
        );
    }

    private void UpdateUniversityBuildingIcon()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null)
            return;

        universityBuildingImage.sprite = buildingIconDatabase.GetIcon(
            university.BusinessType,
            university.CurrentRarity
        );
    }

    private void UpdateUniversityWorkerUI()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        WorkerData worker = university?.Placeable?.GetAssignedWorker();

        bool hasWorker = worker != null;

        OpenWorkerBPPanelButton.SetActive(hasWorker);
        AddWorkerBtn.SetActive(!hasWorker);

        UpdateAddBuildingBPButton(hasWorker);

        universityWorkerImage.sprite = hasWorker
            ? workerIconDatabase.GetFullBodyIcon(
                worker.BusinessType,
                worker.CurrentRarity
            )
            : workerIconDatabase.DefaultInactiveWorkerIcon;
    }

    private void PlayUpgradeButtonBump(Button button)
    {
        RectTransform rect = button.transform as RectTransform;

        rect.DOKill();
        rect.localScale = Vector3.one;

        rect.DOScale(1.15f, 0.15f)
            .SetEase(Ease.OutQuad)
            .SetLoops(2, LoopType.Yoyo);
    }

    public void OpenBuildingBlueprintStudyPanel()
    {
        EventManager.Instance.QueueEvent(
            new BlueprintStudyPanelOpenedEvent(BuildShopCategory.Buildings)
        );
    }

    public void OpenWorkerBlueprintStudyPanel()
    {
        EventManager.Instance.QueueEvent(
            new BlueprintStudyPanelOpenedEvent(BuildShopCategory.Workers)
        );
    }

    public void OpenAndHighlightUpgradeButton(ExperienceType experienceType)
    {
        pendingUpgradeHighlight = experienceType;

        OpenUniversityPanel();

        Button targetButton =
            experienceType == ExperienceType.ForBuilding
                ? upgradeRarityOfUniversityButton
                : upgradeRarityOfWorkerButton;

        if (targetButton.gameObject.activeInHierarchy)
        {
            PlayUpgradeButtonBump(targetButton);
            pendingUpgradeHighlight = null;
        }
    }

    private void UpdateAddBuildingBPButton(bool hasWorker)
    {
        AddBuildingBPButton.interactable = hasWorker;

        AddBuildingBPButton.image.sprite = hasWorker
            ? addBuildingBPButtonActiveSprite
            : addBuildingBPButtonInactiveSprite;

        UpdateBlueprintIconColor(buildingBlueprintIcon, hasWorker);
    }

    private void OnUpgradeUniversityButtonClicked()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null || !university.TryUpgradeRarityWithXP())
            return;

        universityUpgradeButtonShown = false;
        upgradeRarityOfUniversityButton.gameObject.SetActive(false);

        lastDisplayedBuildingXP = university.CurrentXP;
    }

    private void OnUpgradeWorkerButtonClicked()
    {
        WorkerData worker =
            EntityRegistry.Instance.GetWorker(BusinessType.University);

        if (worker == null || !worker.TryUpgradeRarityWithXP())
            return;

        workerUpgradeButtonShown = false;
        upgradeRarityOfWorkerButton.gameObject.SetActive(false);

        lastDisplayedWorkerXP = worker.CurrentXP;

        UpdateUniversityWorkerUI();
        UpdateWorkerExperienceBar(worker);
    }

    private void OnBuildingRarityChanged(BuildingRarityChangedEvent info)
    {
        if (info.Building == null ||
            info.Building.BusinessType != BusinessType.University)
            return;

        if (!universityPanel.activeSelf)
            return;

        CloseUniversityPanel();
    }

    public void TryOpenUniversity()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university != null)
        {
            OpenUniversityPanel();
            return;
        }

        BuildShopSystem.Instance.OpenBuildShop(BuildShopCategory.Buildings);

        BuildShopItemUI targetItem =
            BuildShopSystem.Instance.GetBuildingItem(BusinessType.University);

        TutorialHighlightSystem.Instance.Highlight(
            targetItem.IconAndArrow
        );

        BuildShopSystem.Instance.ScrollUp(1f);
    }

    public void OpenWorkerShop()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        if (university == null || university.Placeable == null)
            return;

        BusinessType workerType =
            university.Placeable.AcceptedBusinessType;

        CloseUniversityPanel();

        BuildShopSystem.Instance.OpenBuildShop(BuildShopCategory.Workers);

        BuildShopItemUI targetItem =
            BuildShopSystem.Instance.GetWorkerItem(workerType);

        if (targetItem != null)
        {
            TutorialHighlightSystem.Instance.Highlight(
                targetItem.IconAndArrow
            );
        }
    }

    public void OpenUniversityPanel()
    {
        UpdateUniversityBuildingIcon();
        UpdateUniversityWorkerUI();

        universityPanel.SetActive(true);
        blackBackground.SetActive(true);

        upgradeRarityOfUniversityButton.gameObject.SetActive(
            universityUpgradeButtonShown
        );

        upgradeRarityOfWorkerButton.gameObject.SetActive(
            workerUpgradeButtonShown
        );

        UpdateExperienceBars();
    }

    public void CloseUniversityPanel()
    {
        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        universityPanel.SetActive(false);
        blackBackground.SetActive(false);

        if (university == null)
            return;

        EventManager.Instance.QueueEvent(
            new BuildingPanelClosedEvent(university)
        );
    }
}