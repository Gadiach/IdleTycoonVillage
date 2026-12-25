using System;
using UnityEngine;
using UnityEngine.UI;

public class BuildingProductionController : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private Timer timer;
    [SerializeField] private TimerUI timerUI;

    [Header("Income UI")]
    [SerializeField] private Image rewardIconImage;
    [SerializeField] private GameObject rewardObject;

    public double StudySecondsLeft => timer.secondsLeft;

    public bool IsRewardReady => rewardObject.activeSelf;

    [SerializeField] private ColorDatabase colorDatabase;

    private bool IsUniversity => buildingData.BusinessType == BusinessType.University;

    [SerializeField] private BlueprintItem currentBlueprint;
    public BlueprintItem CurrentBlueprint => currentBlueprint;

    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;

    private DateTime finishTime;

    private bool isBusinessAutomated;

    private BuildingData buildingData;
    private WorkerData workerData;

    public bool HasActiveStudy => currentBlueprint != null;

    private void OnEnable()
    {
        EventManager.Instance.AddListener<BuildingAutomationChangedEvent>(OnAutomationChanged);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;
        EventManager.Instance.RemoveListener<BuildingAutomationChangedEvent>(OnAutomationChanged);
    }

    private void Awake()
    {
        buildingData = GetComponentInParent<BuildingData>();
    }

    private void Start()
    {

        timer.TimerFinishedEvent.AddListener(OnTimerFinished);

        if (buildingData.Placeable != null && buildingData.Placeable.HasWorker())
        {
            workerData = buildingData.Placeable.GetAssignedWorker();
        }
    }

    public void SetWorker(WorkerData worker)
    {
        workerData = worker;
    }

    public void CollectReward()
    {
        if (IsUniversity)
        {
            CollectBlueprintReward();
            return;
        }

        CollectBusinessReward();
    }

    private void CollectBlueprintReward()
    {
        if (currentBlueprint == null)
            return;

        EventManager.Instance.QueueEvent(
    new BlueprintRewardClaimedEvent(
        currentBlueprint,
        rewardIconImage.rectTransform
    )
);

        CurrencySystem.Instance.AddCurrency(
            currentBlueprint.CurrencyType, 1
        );

        ClearCurrentBlueprint();

        UniversitySystem.Instance.FinishStudy();

        HideReward();
    }

    private void CollectBusinessReward()
    {
        buildingData.CollectIncome();

        EventManager.Instance.QueueEvent(
            new BuildingIncomeCollectedEvent(rewardObject.transform.position)
        );

        SetIncomeButton(false);

        if (!isBusinessAutomated)
        {
            StartProduction();
        }
    }

    public void HideReward()
    {
        timer.StopTimer();

        SetIncomeButton(false);

        timerUI.ResetUI();
    }

    public void StartProduction()
    {
        if (IsUniversity)
            return;

        if (workerData == null)
            return;

        finishTime = DateTime.Now.AddSeconds(workerData.CycleDuration);

        timer.Initialize(finishTime);
        timer.StartTimer();

        timerUI.Initialize(workerData.CycleDuration);
    }

    private void UpdateRewardIcon(BlueprintItem item)
    {
        rewardIconImage.sprite = currencyIconDatabase.GetIcon(item.CurrencyCategory);

        rewardIconImage.color = colorDatabase.GetColor(
            RaritySystem.GetColorCategory(item.CurrentRarity)
        );
    }

    public void StartProduction(BlueprintItem blueprintItem)
    {
        currentBlueprint = blueprintItem;

        UpdateRewardIcon(blueprintItem);

        StartProduction();
    }

    public void StartResearch(BlueprintItem item)
    {
        currentBlueprint = item;

        UpdateRewardIcon(item);

        finishTime = DateTime.Now.AddSeconds(item.StudyTime);

        timer.Initialize(finishTime);
        timer.StartTimer();

        timerUI.Initialize(item.StudyTime);
    }

    private void SetIncomeButton(bool state)
    {
        rewardObject.SetActive(state);
    }

    private void OnAutomationChanged(BuildingAutomationChangedEvent evt)
    {
        if (buildingData != evt.Building)
            return;

        isBusinessAutomated = evt.IsAutomated;

        timerUI.SetAutomationVisual(isBusinessAutomated);

        if (!IsUniversity)
        {
            StartProduction();
        }
    }

    public bool StartStudy(BlueprintItem item)
    {
        if (item == null || HasActiveStudy)
            return false;

        if (!CurrencySystem.Instance.SpendCurrency(
                item.StudyCurrency, item.StudyCost))
            return false;

        StartResearch(item);
        return true;
    }

    public void ClearCurrentBlueprint()
    {
        currentBlueprint = null;
    }

    private void OnTimerFinished()
    {
        SetIncomeButton(true);

        timerUI.SetCompleted();

        if (IsUniversity)
        {
            EventManager.Instance.QueueEvent(
                new BlueprintStudyStateChangedEvent()
            );

            return;
        }

        buildingData.AddIncomeCircle();

        if (isBusinessAutomated)
        {
            StartProduction();
        }
    }
}