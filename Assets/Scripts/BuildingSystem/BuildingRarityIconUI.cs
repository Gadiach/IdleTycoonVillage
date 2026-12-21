using UnityEngine;

public class BuildingRarityIconUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BuildingData buildingData;
    [SerializeField] private SpriteRenderer buildingSpriteRenderer;
    [SerializeField] private BuildingIconDatabase buildingIconDatabase;

    [Header("VFX")]
    [SerializeField] private Transform particleSpawnPoint;

    private BuildingUpgradeVFX buildingUpgradeVFX;

    private Rarities displayedRarity;
    private Sprite pendingUpgradeSprite;

    private void Awake()
    {
        displayedRarity = buildingData.CurrentRarity;

        buildingUpgradeVFX = FindFirstObjectByType<BuildingUpgradeVFX>();
    }

    private void OnEnable()
    {
        EventManager.Instance.AddListener<BuildingRarityChangedEvent>(
    OnBuildingRarityChanged
);

        EventManager.Instance.AddListener<BuildingPanelClosedEvent>(
            OnBuildingPanelClosed);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<BuildingRarityChangedEvent>(
    OnBuildingRarityChanged
);

        EventManager.Instance.RemoveListener<BuildingPanelClosedEvent>(
            OnBuildingPanelClosed);
    }

    private void OnBuildingRarityChanged(BuildingRarityChangedEvent info)
    {
        if (info.Building != buildingData)
            return;

        Rarities newRarity = buildingData.CurrentRarity;

        if (newRarity == displayedRarity)
            return;

        Sprite newSprite = buildingIconDatabase.GetIcon(
            buildingData.BusinessType,
            newRarity
        );

        if (newSprite == null)
            return;

        displayedRarity = newRarity;
        pendingUpgradeSprite = newSprite;
    }

    private void OnBuildingPanelClosed(BuildingPanelClosedEvent info)
    {
        // Реагуємо тільки на закриття панелі цієї будівлі
        if (info.Building != buildingData)
            return;

        if (pendingUpgradeSprite == null)
            return;

        Sprite sprite = pendingUpgradeSprite;
        pendingUpgradeSprite = null;

        if (buildingUpgradeVFX != null)
        {
            buildingUpgradeVFX.Play(
     buildingSpriteRenderer.transform,
     particleSpawnPoint,
     () => buildingSpriteRenderer.sprite = sprite
 );
        }
        else
        {
            buildingSpriteRenderer.sprite = sprite;
        }
    }
}