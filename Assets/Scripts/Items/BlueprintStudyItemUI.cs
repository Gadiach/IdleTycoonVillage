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

    [Header("Study Image")]
    [SerializeField] private Image studyImage;
    [SerializeField] private Sprite studyIconActive;
    [SerializeField] private Sprite studyIconInactive;

    [Header("Study Price")]
    [SerializeField] private TextMeshProUGUI priceTxt;

    [Header("Add Currency Button")]
    [SerializeField] private Button addCurrencyBtn;
    [SerializeField] private GameObject plusImage;

    [Header("Databases")]
    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;
    [SerializeField] private ColorDatabase colorDatabase;

    private BlueprintItem item;

    public void Initialize(BlueprintItem blueprintItem)
    {
        item = blueprintItem;

        InitializeBPImage();
        InitializeProductionTimeTxt();
        SetStudyPrice();

        RefreshUI();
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

        BuildingData university = EntityRegistry.Instance.GetBuilding(BusinessType.University);

        InitializeOwnedNumberTxt();
        ColorBPImage(university);

        SetStudyBPButtonAndImage(university);

        ColorStudyPrice(university);
        SetAddCurrencyBtn(university);
        SetPlusIcon(university);
    }

    public bool IsUsingCurrency(CurrencyType currencyType)
    {
        return item != null &&
               (item.CurrencyType == currencyType ||
                item.StudyCurrency == currencyType);
    }

    private void InitializeBPImage()
    {
        BPImage.sprite =
            currencyIconDatabase.GetIcon(item.CurrencyCategory);
    }

    private void ColorBPImage(BuildingData university)
    {
        bool hasRequiredRarity = IsCorrectRarity(university);

        BPImage.color = colorDatabase.GetColor(
            hasRequiredRarity
                ? RaritySystem.GetColorCategory(item.CurrentRarity)
                : ColorCategory.InactiveUpgradeColor
        );
    }

    private void InitializeOwnedNumberTxt()
    {
        int amount = CurrencySystem.GetCurrencyAmount(item.CurrencyType);

        ownedNumberTxt.text = amount.ToString();
    }

    private void InitializeProductionTimeTxt()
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
        if (!IsCorrectRarity(university))
        {
            priceTxt.color = colorDatabase.GetColor(ColorCategory.InactiveUpgradeColor);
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
            IsEnoughMoneyForStudy() && IsCorrectRarity(university);

        studyBPButton.interactable = canStudy;

        if (canStudy)
        {
            studyBPButton.image.sprite = studyButtonActive;
            studyImage.sprite = studyIconActive;
        }
        else
        {
            studyBPButton.image.sprite = studyButtonInactive;
            studyImage.sprite = studyIconInactive;
        }
    }

    public void OnAddCurrencyBtnClicked()
    {
        EventManager.Instance.QueueEvent(
            new OnAddCurrencyBtnClickedEvent()
        );
    }

    private void SetAddCurrencyBtn(BuildingData university)
    {
        addCurrencyBtn.interactable = IsCorrectRarity(university) && !IsEnoughMoneyForStudy();
    }

    private void SetPlusIcon(BuildingData university)
    {
        plusImage.SetActive(IsCorrectRarity(university) && !IsEnoughMoneyForStudy());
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