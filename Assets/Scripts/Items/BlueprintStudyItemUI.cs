using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlueprintStudyItemUI : MonoBehaviour
{
    [Header("Blueprint")]
    [SerializeField] private Image blueprintImage;
    [SerializeField] private TextMeshProUGUI ownedAmountText;
    [SerializeField] private TextMeshProUGUI productionTimeText;

    [Header("Study Button")]
    [SerializeField] private Button studyButton;
    [SerializeField] private Sprite activeBtn;
    [SerializeField] private Sprite inactiveBtn;

    [Header("Study Image")]
    [SerializeField] private Image studyImage;
    [SerializeField] private Sprite studyIconActive;
    [SerializeField] private Sprite studyIconInactive;

    [Header("Add Coins Button")]
    [SerializeField] private Button addCoinBtn;
    [SerializeField] private Image addCoinIcon;
    [SerializeField] private GameObject notEnoughMoneyCross;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private CurrencyCategory studyCurrencyIconCategory;

    [Header("Not Enough Money Visuals")]
    [SerializeField] private Color notEnoughMoneyPriceColor = Color.red;
    [SerializeField] private float notEnoughMoneyScale = 1.2f;

    [Header("Databases")]
    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;
    [SerializeField] private ColorDatabase colorDatabase;

    private BlueprintItem item;

    private Vector3 originalAddCoinButtonScale;
    private float originalPriceFontSize;
    private Color originalPriceColor;

    private void Awake()
    {
        originalAddCoinButtonScale = addCoinBtn.transform.localScale;
        originalPriceFontSize = priceText.fontSize;
        originalPriceColor = priceText.color;
    }

    public void Initialize(BlueprintItem blueprintItem)
    {
        item = blueprintItem;

        InitializeIcon();
        UpdateOwnedAmount();
        UpdateStudyTime();
        UpdateStudyPrice();
        UpdateStudyButtonState();
    }

    private void InitializeIcon()
    {
        blueprintImage.sprite =
            currencyIconDatabase.GetIcon(item.CurrencyCategory);
    }

    public void UpdateOwnedAmount()
    {
        if (item == null)
            return;

        int amount = CurrencySystem.GetCurrencyAmount(
            item.CurrencyType
        );

        ownedAmountText.text = amount.ToString();
    }

    private void UpdateStudyTime()
    {
        float seconds = item.StudyTime;

        if (seconds >= 3600)
            productionTimeText.text = $"{seconds / 3600:0.#}h";
        else if (seconds >= 60)
            productionTimeText.text = $"{seconds / 60:0.#}m";
        else
            productionTimeText.text = $"{seconds:0.#}s";
    }

    private void UpdateStudyPrice()
    {
        priceText.text = item.StudyCost.ToString();

        addCoinIcon.sprite =
            currencyIconDatabase.GetIcon(studyCurrencyIconCategory);
    }

    public void UpdateStudyButtonState()
    {
        if (item == null)
            return;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(BusinessType.University);

        bool hasRequiredRarity = university != null &&
            RaritySystem.IsRaritySufficient(
                university.CurrentRarity,
                item.CurrentRarity
            );

        bool hasEnoughMoney =
            CurrencySystem.GetCurrencyAmount(item.StudyCurrency)
            >= item.StudyCost;

        bool canStudy = hasRequiredRarity && hasEnoughMoney;

        studyButton.interactable = canStudy;

        Sprite buttonSprite = canStudy
            ? activeBtn
            : inactiveBtn;

        studyButton.image.sprite = buttonSprite;

        studyImage.sprite = canStudy
            ? studyIconActive
            : studyIconInactive;

        blueprintImage.color = colorDatabase.GetColor(
            hasRequiredRarity
                ? RaritySystem.GetColorCategory(item.CurrentRarity)
                : ColorCategory.InactiveUpgradeColor
        );

        UpdateMoneyVisuals(hasRequiredRarity && !hasEnoughMoney);
    }

    private void UpdateMoneyVisuals(bool notEnoughMoney)
    {
        notEnoughMoneyCross.SetActive(notEnoughMoney);

        addCoinBtn.transform.localScale = notEnoughMoney
            ? originalAddCoinButtonScale * notEnoughMoneyScale
            : originalAddCoinButtonScale;

        priceText.fontSize = notEnoughMoney
            ? originalPriceFontSize * notEnoughMoneyScale
            : originalPriceFontSize;

        priceText.color = notEnoughMoney
            ? notEnoughMoneyPriceColor
            : originalPriceColor;
    }

    public bool IsUsingCurrency(CurrencyType currencyType)
    {
        return item != null &&
               (item.CurrencyType == currencyType ||
                item.StudyCurrency == currencyType);
    }
}