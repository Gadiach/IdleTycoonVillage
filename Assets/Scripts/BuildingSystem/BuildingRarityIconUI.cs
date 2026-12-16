using UnityEngine;

public class BuildingRarityIconUI : MonoBehaviour
{
    [SerializeField] private BuildingData buildingData;
    [SerializeField] private SpriteRenderer buildingSpriteRenderer;
    [SerializeField] private BuildingIconDatabase buildingIconDatabase;

    private void OnEnable()
    {
        EventManager.Instance.AddListener<BuildingTierOrRarityChangedEvent>(
            OnBuildingRarityChanged);
    }

    private void OnDisable()
    {
        if (EventManager.Instance == null)
            return;

        EventManager.Instance.RemoveListener<BuildingTierOrRarityChangedEvent>(
            OnBuildingRarityChanged);
    }

    private void OnBuildingRarityChanged(BuildingTierOrRarityChangedEvent info)
    {
        if (info.Building != buildingData)
            return;

        UpdateIcon();
    }

    public void UpdateIcon()
    {
        Sprite icon = buildingIconDatabase.GetIcon(
            buildingData.BusinessType,
            buildingData.CurrentRarity
        );

        if (icon != null)
            buildingSpriteRenderer.sprite = icon;
    }
}