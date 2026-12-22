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
    [SerializeField] private Image studyImage;
    [SerializeField] private Image priceCurrencyImage;
    [SerializeField] private TextMeshProUGUI priceText;

    [Header("Button Sprites")]
    [SerializeField] private Sprite activeButtonSprite;
    [SerializeField] private Sprite inactiveButtonSprite;

    [Header("Databases")]
    [SerializeField] private CurrencyIconDatabase currencyIconDatabase;
    [SerializeField] private ColorDatabase colorDatabase;

    private BlueprintItem item;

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

        blueprintImage.color = colorDatabase.GetColor(
            RaritySystem.GetColorCategory(item.CurrentRarity)
        );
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

        // StudyCurrency зараз Coins.
        // Встанови відповідну іконку монет
        // через CurrencyIconDatabase.
    }

    public void UpdateStudyButtonState()
    {
        if (item == null)
            return;

        BuildingData university =
            EntityRegistry.Instance.GetBuilding(
                BusinessType.University
            );

        bool canStudy = university != null &&
            RaritySystem.IsRaritySufficient(
                university.CurrentRarity,
                item.CurrentRarity
            );

        studyButton.interactable = canStudy;

        studyButton.image.sprite = canStudy
            ? activeButtonSprite
            : inactiveButtonSprite;

        if (studyImage != null)
        {
            studyImage.color = colorDatabase.GetColor(
                canStudy
                    ? ColorCategory.ActiveUpgradeColor
                    : ColorCategory.InactiveUpgradeColor
            );
        }
    }

    public bool IsUsingCurrency(CurrencyType currencyType)
    {
        return item != null &&
               item.CurrencyType == currencyType;
    }
}