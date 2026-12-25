using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlueprintStudyItemUI : MonoBehaviour
{
    [SerializeField] private Image BPImage;
    [SerializeField] private TextMeshProUGUI ownedNumberTxt;
    [SerializeField] private TextMeshProUGUI productionTimeTxt;

    [Header("Study Button")]
    [SerializeField] private Button studyBPButton;
    [SerializeField] private Sprite studyButtonActive;
    [SerializeField] private Sprite studyButtonInactive;

    [Header("Claim Reward")]
    [SerializeField] private Button claimRewardBtn;
    [SerializeField] private Image claimBtnBPImage;

    [Header("Study Image")]
    [SerializeField] private Image studyImage;
    [SerializeField] private Sprite studyIconActive;
    [SerializeField] private Sprite studyIconInactive;

    [Header("Study Price")]
    [SerializeField] private TextMeshProUGUI priceTxt;

    [Header("Add Currency Button")]
    [SerializeField] private Button addCurrencyBtn;
    [SerializeField] private GameObject plusImage;

    [Header("Colored Outline")]
    [SerializeField] private Image coloredOutline;

    [Header("Databases")]
    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;
    [SerializeField] private ColorDatabase colorDatabase;

    private BlueprintItem item;

    public void Initialize(BlueprintItem blueprintItem)
    {
        item = blueprintItem;

        SetBPImage();
        SetProductionTimeTxt();
        SetStudyPrice();
        SetClaimRewardColor();
        RefreshUI();
    }

    private void Update()
    {
        if (item == null)
            return;

        if (UniversitySystem.Instance.CurrentBlueprint != item)
            return;

        UpdateStudyTimer();
    }

    private void UpdateStudyTimer()
    {
        int totalSeconds = Mathf.CeilToInt(
            (float)UniversitySystem.Instance.StudySecondsLeft
        );

        totalSeconds = Mathf.Max(0, totalSeconds);

        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        productionTimeTxt.text = hours > 0
            ? $"{hours:00}:{minutes:00}:{seconds:00}"
            : $"{minutes:00}:{seconds:00}";
    }

    private void SetClaimRewardColor()
    {
        claimRewardBtn.image.color = colorDatabase.GetColor(
            ColorCategory.ClaimRewardColor
        );
    }


    public void OnStudyButtonClicked()
    {
        if (item == null)
            return;

        UniversitySystem.Instance.StartStudy(item);


    }

    public void RefreshUI()
    {
        if (item == null)
            return;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        SetOwnedNumberTxt();
        ColorBPImage(university);

        SetStudyBPButtonAndImage(university);
        SetColoredOutline();
        SetClaimReward();

        ColorStudyPrice(university);
        SetAddCurrencyBtn(university);
        SetPlusIcon(university);

        if (UniversitySystem.Instance.CurrentBlueprint == item)
        {
            UpdateStudyTimer();
        }
        else
        {
            SetProductionTimeTxt();
        }
    }

    public bool IsUsingCurrency(CurrencyType currencyType)
    {
        return item != null &&
               (item.CurrencyType == currencyType ||
                item.StudyCurrency == currencyType);
    }

    private void SetColoredOutline()
    {
        bool isCurrentStudy =
            UniversitySystem.Instance.CurrentBlueprint == item;

        coloredOutline.gameObject.SetActive(isCurrentStudy);

        if (!isCurrentStudy)
            return;

        ColorCategory category =
            UniversitySystem.Instance.IsRewardReady
                ? ColorCategory.ImprovementColor
                : RaritySystem.GetColorCategory(item.CurrentRarity);

        coloredOutline.color = colorDatabase.GetColor(category);
    }

    private void SetClaimReward()
    {
        bool canClaim =
            UniversitySystem.Instance.CurrentBlueprint == item &&
            UniversitySystem.Instance.IsRewardReady;

        claimRewardBtn.gameObject.SetActive(canClaim);
    }

    public void OnClaimRewardClicked()
    {
        if (item == null)
            return;

        if (UniversitySystem.Instance.CurrentBlueprint != item)
            return;

        UniversitySystem.Instance.ClaimReward();
    }

    private void SetBPImage()
    {
        Sprite sprite = currencyIconDatabase.GetIcon(
            item.CurrencyCategory
        );

        BPImage.sprite = sprite;
        claimBtnBPImage.sprite = sprite;
    }

    private void ColorBPImage(BuildingData university)
    {
        bool hasRequiredRarity = IsCorrectRarity(university);

        Color color = colorDatabase.GetColor(
            hasRequiredRarity
                ? RaritySystem.GetColorCategory(item.CurrentRarity)
                : ColorCategory.InactiveUpgradeColor
        );

        BPImage.color = color;
        claimBtnBPImage.color = color;
    }

    private void SetOwnedNumberTxt()
    {
        int amount = CurrencySystem.GetCurrencyAmount(item.CurrencyType);

        ownedNumberTxt.text = amount.ToString();
    }

    private void SetProductionTimeTxt()
    {
        float seconds = item.StudyTime;

        if (seconds >= 3600)
            productionTimeTxt.text = $"{seconds / 3600:0.#}h";
        else if (seconds >= 60)
            productionTimeTxt.text = $"{seconds / 60:0.#}m";
        else
            productionTimeTxt.text = $"{seconds:0.#}s";
    }

    private void SetStudyPrice()
    {
        priceTxt.text = item.StudyCost.ToString();
    }

    private void ColorStudyPrice(BuildingData university)
    {
        if (UniversitySystem.Instance.IsStudyInProgress ||
            !IsCorrectRarity(university))
        {
            priceTxt.color = colorDatabase.GetColor(
                ColorCategory.InactiveUpgradeColor
            );
        }
        else if (!IsEnoughMoneyForStudy())
        {
            priceTxt.color = Color.red;
        }
        else
        {
            priceTxt.color = Color.white;
        }
    }

    private void SetStudyBPButtonAndImage(BuildingData university)
    {
        bool canStudy =
            !UniversitySystem.Instance.IsStudyInProgress &&
            IsEnoughMoneyForStudy() &&
            IsCorrectRarity(university);

        studyBPButton.interactable = canStudy;

        studyBPButton.image.sprite = canStudy
            ? studyButtonActive
            : studyButtonInactive;

        studyImage.sprite = canStudy
            ? studyIconActive
            : studyIconInactive;
    }

    public void OnAddCurrencyBtnClicked()
    {
        EventManager.Instance.QueueEvent(
            new OnAddCurrencyBtnClickedEvent()
        );
    }

    private void SetAddCurrencyBtn(BuildingData university)
    {
        addCurrencyBtn.interactable =
            !UniversitySystem.Instance.IsStudyInProgress &&
            IsCorrectRarity(university) &&
            !IsEnoughMoneyForStudy();
    }

    private void SetPlusIcon(BuildingData university)
    {
        plusImage.SetActive(
            !UniversitySystem.Instance.IsStudyInProgress &&
            IsCorrectRarity(university) &&
            !IsEnoughMoneyForStudy()
        );
    }

    private bool IsCorrectRarity(BuildingData university)
    {
        if (university == null)
            return false;

        return RaritySystem.IsRaritySufficient(
            university.CurrentRarity,
            item.CurrentRarity
        );
    }

    private bool IsEnoughMoneyForStudy()
    {
        return CurrencySystem.GetCurrencyAmount(item.StudyCurrency)
               >= item.StudyCost;
    }
}