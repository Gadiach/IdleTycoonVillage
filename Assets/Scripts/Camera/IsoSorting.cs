using UnityEngine;

public class IsoSorting : MonoBehaviour
{
    private BuildingPlaceable buildingPlaceable;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        buildingPlaceable = GetComponent<BuildingPlaceable>();
        spriteRenderer = buildingPlaceable.SpriteRenderer;
    }

    private void Update()
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.sortingOrder =
            Mathf.RoundToInt(transform.position.y * -10);
    }
}